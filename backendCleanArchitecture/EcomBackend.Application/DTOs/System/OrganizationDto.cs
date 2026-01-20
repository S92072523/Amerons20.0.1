using System;

namespace EcomBackend.Application.DTOs.System
{
    public class OrganizationDto
    {
        public Guid OrganizationId { get; set; }
        public string OrganizationType { get; set; } = null!;
        public string LegalName { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string CountryCode { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
