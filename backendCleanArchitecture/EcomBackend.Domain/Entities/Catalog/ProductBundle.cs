using System;

namespace EcomBackend.Domain.Entities.Catalog
{
    public class ProductBundle
    {
        public Guid ProductBundleId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int ItemCount { get; set; }
        public bool IsActive { get; set; }
    }
}
