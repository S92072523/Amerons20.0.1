using System;

namespace EcomBackend.Application.DTOs.Analytics
{
    public class ErrorEventDto
    {
        public long ErrorEventId { get; set; }
        public string? SessionId { get; set; }
        public Guid? CustomerId { get; set; }
        public string Severity { get; set; } = null!;
        public string Source { get; set; } = null!;
        public string? ErrorCode { get; set; }
        public string? Message { get; set; }
        public string? Url { get; set; }
        public string? UserAgent { get; set; }
        public DateTime OccurredAt { get; set; }
        public bool IsActive { get; set; }
    }
}
