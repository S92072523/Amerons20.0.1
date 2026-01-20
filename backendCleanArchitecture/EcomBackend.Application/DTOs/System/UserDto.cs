using System;

namespace EcomBackend.Application.DTOs.System
{
    public class UserDto
    {
        public Guid UserId { get; set; }
        public Guid? OrganizationId { get; set; }
        public string Email { get; set; } = null!;
        public string? PhonePrimaryE164 { get; set; }
        public string? PhoneSecondaryE164 { get; set; }
        public string GivenName { get; set; } = null!;
        public string FamilyName { get; set; } = null!;
        public string? OrganizationName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
