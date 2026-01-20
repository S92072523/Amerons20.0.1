using System;

namespace EcomBackend.Domain.Entities.Catalog
{
    public class ProductBundleItem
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
