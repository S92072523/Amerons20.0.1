using System;

namespace EcomBackend.Application.DTOs.Sales
{
    public class CartItemDetailDto
    {
        public Guid CartId { get; set; }
        public int LineNumber { get; set; }
        public Guid ProductVariantId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string? ColorName { get; set; }
        public string? Size { get; set; }
        public string StatusLabel { get; set; } = "In Stock";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public string? ImageUrl { get; set; }
        public string? OptionSummary { get; set; }
    }
}
