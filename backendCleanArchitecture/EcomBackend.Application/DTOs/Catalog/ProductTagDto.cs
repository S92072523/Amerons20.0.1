using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class ProductTagDto
    {
        public Guid ProductTagId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string TagCode { get; set; } = null!;
        public string TagLabel { get; set; } = null!;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
