using System;

namespace EcomBackend.Application.DTOs.Marketing
{
    public class SubscriptionDto
    {
        public Guid SubscriptionId { get; set; }
        public Guid CustomerId { get; set; }
    // Make personal fields optional for create operations when only CustomerId is provided
    // (the repository will join CustomerAccounts when returning rows).
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
        public string? PhoneE164 { get; set; }
        public string Channel { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
