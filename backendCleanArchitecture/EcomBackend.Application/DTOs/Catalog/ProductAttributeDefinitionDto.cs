using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class ProductAttributeDefinitionDto
    {
        public Guid ProductAttributeDefinitionId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string DataType { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
