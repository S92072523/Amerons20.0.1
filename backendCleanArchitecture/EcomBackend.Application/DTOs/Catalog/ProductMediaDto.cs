using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class ProductMediaDto
    {
        public Guid ProductMediaId { get; set; }
        public Guid? ProductId { get; set; }
        public string? ProductName { get; set; }
        public Guid? ProductVariantId { get; set; }
        public string? VariantSku { get; set; }
        public string MediaType { get; set; } = null!;
        public string Url { get; set; } = null!;
        public string? AltText { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
