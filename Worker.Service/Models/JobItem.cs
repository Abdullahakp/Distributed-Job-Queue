using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Worker.Service.Models
{
    public class JobItem
    {
        public string Id { get; set; } = default!;
        public string Type { get; set; } = default!;
        public string Payload { get; set; } = default!;
        public string Status { get; set; } = default!;
        public int Attempts { get; set; }
        public DateTime CreatedAt { get; set; }
        public int MaxAttempts { get; set; } = 3;
    }
}
