using System;

namespace EcomBackend.Domain.Entities.Analytics
{
    public class SearchEvent
    {
        public long SearchEventId { get; set; }
        public string SessionId { get; set; } = null!;
        public Guid? CustomerId { get; set; }
        public string QueryText { get; set; } = null!;
        public string? FiltersJson { get; set; }
        public int ResultsCount { get; set; }
        public Guid? SelectedProductId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
