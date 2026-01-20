using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class CategoryDto
    {
        public Guid CategoryId { get; set; }
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
        // Optional menu title used by frontend navigation
        public string? Title { get; set; }
        public Guid? ParentCategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
