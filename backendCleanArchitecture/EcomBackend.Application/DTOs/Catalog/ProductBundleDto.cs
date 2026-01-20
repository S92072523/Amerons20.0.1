using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class ProductBundleDto
    {
        public Guid ProductBundleId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int ItemCount { get; set; }
        public bool IsActive { get; set; }
    }
}
