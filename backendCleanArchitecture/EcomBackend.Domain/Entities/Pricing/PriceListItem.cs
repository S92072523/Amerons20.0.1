using System;

namespace EcomBackend.Domain.Entities.Pricing
{
    public class PriceListItem
    {
        public Guid PriceListId { get; set; }
        public Guid ProductVariantId { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? CompareAtPrice { get; set; }
        public string PriceListName { get; set; } = null!;
        public string CurrencyCode { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public string VariantSku { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
