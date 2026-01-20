using System;

namespace EcomBackend.Domain.Entities.Marketing
{
    public class Subscription
    {
        public Guid SubscriptionId { get; set; }
        public Guid CustomerId { get; set; }
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? PhoneE164 { get; set; }
        public string Channel { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
