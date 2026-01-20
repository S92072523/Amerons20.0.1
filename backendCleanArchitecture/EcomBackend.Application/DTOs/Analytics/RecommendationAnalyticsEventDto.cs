using System;

namespace EcomBackend.Application.DTOs.Analytics
{
    public class RecommendationAnalyticsEventDto
    {
        public long RecommendationEventId { get; set; }
        public string SessionId { get; set; } = null!;
        public Guid? CustomerId { get; set; }
        public string AlgorithmCode { get; set; } = null!;
        public string ContextType { get; set; } = null!;
        public Guid? ContextId { get; set; }
        public Guid ProductId { get; set; }
        public int Position { get; set; }
        public string EventType { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
