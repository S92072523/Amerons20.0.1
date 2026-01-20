using System;

namespace EcomBackend.Domain.Entities.Catalog
{
    public class ProductType
    {
        public Guid ProductTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
