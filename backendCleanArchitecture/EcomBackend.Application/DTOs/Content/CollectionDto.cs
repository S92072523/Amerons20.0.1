using System;

namespace EcomBackend.Application.DTOs.Content
{
    public class CollectionDto
    {
        public Guid CollectionId { get; set; }
        public string Slug { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
