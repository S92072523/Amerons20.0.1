using System;

namespace EcomBackend.Application.DTOs.Operations
{
    public class OutboxEventDto
    {
        public long OutboxEventId { get; set; }
        public string AggregateType { get; set; } = null!;
        public Guid AggregateId { get; set; }
        public string EventType { get; set; } = null!;
        public string PayloadJson { get; set; } = null!;
        public DateTime OccurredAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
