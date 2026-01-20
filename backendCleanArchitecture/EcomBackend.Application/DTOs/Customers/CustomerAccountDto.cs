using System;

namespace EcomBackend.Application.DTOs.Customers
{
    public class CustomerAccountDto
    {
        public Guid CustomerId { get; set; }
        public string Email { get; set; } = null!;
        public string? PhoneE164 { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public Guid? DefaultAddressId { get; set; }
        public string? DefaultAddress { get; set; }  // Resolved: Line1 from CustomerAddresses
        public string? LoyaltyTier { get; set; }
        public int Points { get; set; }
        public bool MarketingOptIn { get; set; }
        public bool IsBusiness { get; set; }
        public string? BusinessName { get; set; }
        public string? TaxRegistrationNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool EmailVerified { get; set; }
        public string? GoogleSubjectId { get; set; }
        public string? FacebookUserId { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public int FailedLoginCount { get; set; }
        public DateTime? LockoutUntil { get; set; }
    }
}
