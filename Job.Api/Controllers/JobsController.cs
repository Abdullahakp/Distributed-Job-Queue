using Job.Api.Models;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using System.Text.Json;

namespace Job.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IDatabase _db;

        public JobsController(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        public record EnqueueRequest(string Type, string Payload);


        [HttpPost]
        public async Task<IActionResult> Enqueue([FromBody] EnqueueRequest req)
        {
            var job = new JobItem
            {
                Id = Guid.NewGuid().ToString(),
                Type = req.Type,
                Payload = req.Payload,
                Status = "Queued",
                Attemps = 0,
                CreatedAt = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(job);

            await _db.ListLeftPushAsync("queue:jobs", json);

            await _db.StringSetAsync($"job:{job.Id}", json);

            return Ok(job);
        }
        [HttpGet]
        public async Task<IActionResult> Get(string id)
        {
            var json = await _db.StringGetAsync($"job:{id}");
            if(json.IsNullOrEmpty) return NotFound();

            var job = JsonSerializer.Deserialize<JobItem>(json);
            return Ok(job);
        }

    }
}
