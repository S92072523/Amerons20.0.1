using System;

namespace EcomBackend.Application.DTOs.Analytics
{
    public class SessionEventDto
    {
        public string SessionId { get; set; } = null!;
        public Guid? CustomerId { get; set; }
        public DateTime FirstSeenAt { get; set; }
        public DateTime LastSeenAt { get; set; }
        public bool IsNewVisitor { get; set; }
        public string? DeviceType { get; set; }
        public string? CountryCode { get; set; }
        public string? Region { get; set; }
        public string? City { get; set; }
        public string? LandingPageUrl { get; set; }
        public string? LandingPageType { get; set; }
        public string? UtmSource { get; set; }
        public string? UtmMedium { get; set; }
        public string? UtmCampaign { get; set; }
        public string? UtmContent { get; set; }
        public string? UtmTerm { get; set; }
    }
}
