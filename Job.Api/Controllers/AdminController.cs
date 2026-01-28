using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace Job.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IDatabase _db;

        public AdminController(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        [HttpGet]
        public async Task<IActionResult> GetMetrics()
        {
            var processed = await _db.StringGetAsync("metrics:processed");
            var failed = await _db.StringGetAsync("metrics:failed");
            var queueLength = await _db.ListLengthAsync("queue:jobs");
            var deadLength = await _db.ListLengthAsync("queue:dead");

            return Ok(new
            {
                processed = (long)(processed.IsNull ? 0:processed),
                failed=(long)(failed.IsNull ? 0 :failed),
                queueLength,
                deadLetterLength=deadLength
            });
        }
    }
}
