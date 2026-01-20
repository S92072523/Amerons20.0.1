using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class ProductVariantDto
    {
        public Guid ProductVariantId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string Sku { get; set; } = null!;
        public string? Barcode { get; set; }
        public string? ColorName { get; set; }
        public string? ColorHex { get; set; }
        public string? FinishOptions { get; set; }
        public string? OptionJson { get; set; }
        public decimal? WidthIn { get; set; }
        public decimal? DepthIn { get; set; }
        public decimal? HeightIn { get; set; }
        public decimal? WeightLb { get; set; }
        public bool MadeToOrder { get; set; }
        public int? LeadTimeDays { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
