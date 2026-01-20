using System;

namespace EcomBackend.Application.DTOs.Pricing
{
    public class PriceListItemDto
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
