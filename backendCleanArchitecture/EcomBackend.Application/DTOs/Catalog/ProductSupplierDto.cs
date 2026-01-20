using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class ProductSupplierDto
    {
        public Guid ProductSupplierId { get; set; }
        public Guid ProductVariantId { get; set; }
        public string VariantSku { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public Guid OrganizationId { get; set; }
        public string SupplierName { get; set; } = null!;
        public string? SupplierSku { get; set; }
        public decimal? CostPrice { get; set; }
        public int MinimumOrderQuantity { get; set; }
        public int? LeadTimeDays { get; set; }
        public bool IsPreferred { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
