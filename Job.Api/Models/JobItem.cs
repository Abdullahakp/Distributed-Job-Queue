namespace Job.Api.Models
{
    public class JobItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Type { get; set; } = default!;
        public string Payload { get; set; } = default!;
        public string Status { get; set; } = default!;
        public int Attemps { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int MaxAttempts { get; set; } = 3;
    }
}
