using System;

namespace EcomBackend.Application.DTOs.Analytics
{
    public class SearchEventDto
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
