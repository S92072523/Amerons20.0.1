using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class ProductTypeDto
    {
        public Guid ProductTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
