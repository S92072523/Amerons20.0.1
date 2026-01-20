using System;

namespace EcomBackend.Application.DTOs.Customers
{
    public class CustomerAddressDto
    {
        public Guid AddressId { get; set; }
        public Guid? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string Line1 { get; set; } = null!;
        public string? Line2 { get; set; }
        public string City { get; set; } = null!;
        public string? Region { get; set; }
        public string PostalCode { get; set; } = null!;
        public string CountryCode { get; set; } = null!;
        public bool IsBusiness { get; set; }
        public bool IsActive { get; set; }
    }
}
