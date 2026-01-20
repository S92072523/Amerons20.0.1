using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class ProductAttributeValueDto
    {
        public Guid ProductAttributeValueId { get; set; }
        public Guid ProductAttributeDefinitionId { get; set; }
        public string AttributeCode { get; set; } = null!;
        public string AttributeName { get; set; } = null!;
        public Guid? ProductId { get; set; }
        public string? ProductName { get; set; }
        public Guid? ProductVariantId { get; set; }
        public string? VariantSku { get; set; }
        public string? ValueText { get; set; }
        public decimal? ValueNumber { get; set; }
        public bool? ValueBit { get; set; }
        public DateTime? ValueDate { get; set; }
        public bool IsActive { get; set; }
    }
}
