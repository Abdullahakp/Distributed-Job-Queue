using StackExchange.Redis;
using System.Diagnostics;
using System.Text.Json;
using Worker.Service.Models;

namespace Worker.Service
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IConnectionMultiplexer _redis;
        private IDatabase _db = default;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
            _redis = ConnectionMultiplexer.Connect("localhost:6379");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker started,waiting for jobs...");
            _db = _redis.GetDatabase();
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = await _db.ListRightPopAsync("queue:jobs");

                if (result.IsNullOrEmpty)
                {
                    await Task.Delay(500, stoppingToken);
                    continue;
                }

                var job = JsonSerializer.Deserialize<JobItem>(result);
                if (job == null) continue;

                await ProcessJob(job, stoppingToken);

                await RequeueStuckJobs();
                await Task.Delay(5000,stoppingToken);
            }
        }
        private async Task ProcessJob(JobItem job, CancellationToken token)
        {
            try
            {
                _logger.LogInformation("Processing job{jobId}", job.Id);

                //kuyruktaki bekleyen iþi iþleme al
                job.Status = "Processing";
                job.Attempts++;  //kaçýncý deneme olduðunu tut

                await _db.StringSetAsync($"job:{job.Id}", JsonSerializer.Serialize(job));

                //Visibility için (worker ölürse eðer bunu anlamak için bir TTL koyuyorum önemli olan nokta burasý)
                await _db.StringSetAsync($"processing:{job.Id}", "1", TimeSpan.FromSeconds(60));

                if (job.Type == "FailTest")
                {
                    throw new Exception("Simulated failure");
                }
                //iþ sümülsyonu için bir süre belirtiyorum.
                await Task.Delay(30000, token);

                //iþleme alýnan iþ Processing den baþarýlý þekilde bittiyse sonuc Completed olarak dön bana
                job.Status = "Completed";
                await _db.StringSetAsync($"job:{job.Id}", JsonSerializer.Serialize(job));

                //iþlem tamamlandý artýk processing temizlemem gerekli baþka bir iþlem sýraya geçince sorun yaþamamak için
                await _db.KeyDeleteAsync($"processing:{job.Id}");

                await _db.StringIncrementAsync("metrics:processed");

                _logger.LogInformation("Completed job{JobId}", job.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? Job failed {JobId}", job.Id);

                if (job.Attempts < job.MaxAttempts)
                {
                    job.Status = "Queued";

                    await _db.StringSetAsync(
                        $"job:{job.Id}",
                        JsonSerializer.Serialize(job));

                    await _db.ListLeftPushAsync(
                        "queue:jobs",
                        JsonSerializer.Serialize(job));

                    _logger.LogWarning(
                        "?? Retrying job {JobId} (Attempt {Attempt})",
                        job.Id,
                        job.Attempts);
                }
                else
                {
                    job.Status = "Dead";

                    await _db.StringSetAsync(
                        $"job:{job.Id}",
                        JsonSerializer.Serialize(job));

                    await _db.ListLeftPushAsync(
                        "queue:dead",
                        JsonSerializer.Serialize(job));
                    await _db.StringIncrementAsync("metrics:failed");

                    _logger.LogCritical(
                        "?? Job moved to DLQ {JobId}",
                        job.Id);
                }

                await _db.KeyDeleteAsync($"processing:{job.Id}");
            }
        }

        private async Task RequeueStuckJobs()
        {
            var server = _redis.GetServer(_redis.GetEndPoints().First());
            var keys = server.Keys(pattern: "job:*");

            foreach(var key in keys)
            {
                var jobJson = await _db.StringGetAsync(key);
                if (jobJson.IsNullOrEmpty)
                {

                    var job = JsonSerializer.Deserialize<JobItem>(jobJson);
                    if (job == null) continue;

                    if (job.Status == "Processing")
                    {
                        var processingKeyExists = await _db.KeyExistsAsync($"processing:{job.Id}");

                        if (!processingKeyExists)
                        {
                            _logger.LogWarning("Requeue stuck job {JobId}", job.Id);

                            job.Status = "Queued";
                            await _db.StringSetAsync($"job:{job.Id}", JsonSerializer.Serialize(job));

                            await _db.ListLeftPushAsync("queue:jobs",JsonSerializer.Serialize(job));
                        }
                    }
                }
                continue;
            }
        }

    }
}
