using System;

namespace EcomBackend.Application.DTOs.Analytics
{
    public class PerformanceEventDto
    {
        public long PerformanceEventId { get; set; }
        public string? SessionId { get; set; }
        public string? PageType { get; set; }
        public string Url { get; set; } = null!;
        public int LoadTimeMs { get; set; }
        public int? FirstContentfulPaintMs { get; set; }
        public int? LargestContentfulPaintMs { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
