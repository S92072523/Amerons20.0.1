using System;

namespace EcomBackend.Domain.Entities.Pricing
{
    public class PriceList
    {
        public Guid PriceListId { get; set; }
        public string Name { get; set; } = null!;
        public string CurrencyCode { get; set; } = null!;
        public string? CountryCode { get; set; }
        public string? Channel { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
    }
}
