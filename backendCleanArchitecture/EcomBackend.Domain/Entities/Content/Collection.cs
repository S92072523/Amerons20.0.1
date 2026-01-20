using System;

namespace EcomBackend.Domain.Entities.Content
{
    public class Collection
    {
        public Guid CollectionId { get; set; }
        public string Slug { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
