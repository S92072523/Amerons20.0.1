using System;

namespace EcomBackend.Domain.Entities.Analytics
{
    public class RecommendationAnalyticsEvent
    {
        public long RecommendationEventId { get; set; }
        public string SessionId { get; set; } = null!;
        public Guid? CustomerId { get; set; }
        public string AlgorithmCode { get; set; } = null!;
        public string ContextType { get; set; } = null!;
        public Guid? ContextId { get; set; }
        public Guid ProductId { get; set; }
        public int Position { get; set; }
        public string EventType { get; set; } = null!; // IMPRESSION or CLICK
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
