using System;

namespace EcomBackend.Application.DTOs.Analytics
{
    public class VisitEventDto
    {
        public long VisitEventId { get; set; }
        public string SessionId { get; set; } = null!;
        public Guid? CustomerId { get; set; }
        public string EventType { get; set; } = null!;
        public string? PageType { get; set; }
        public string Url { get; set; } = null!;
        public string? ReferrerUrl { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? ProductVariantId { get; set; }
        public Guid? OrderId { get; set; }
        public long? SearchEventId { get; set; }
        public string? UserAgent { get; set; }
        public string? IpAddress { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
