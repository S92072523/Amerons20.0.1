using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class ProductBundleItemDto
    {
        public Guid ProductBundleId { get; set; }
        public string BundleName { get; set; } = null!;
        public Guid ProductVariantId { get; set; }
        public string VariantSku { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public int Quantity { get; set; }
        public bool IsActive { get; set; }
    }
}
