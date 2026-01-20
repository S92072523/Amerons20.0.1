using System;

namespace EcomBackend.Application.DTOs.Content
{
    public class CollectionProductDto
    {
        public string CollectionProductId { get; set; } = null!;
        public Guid CollectionId { get; set; }
        public string CollectionName { get; set; } = null!;
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
