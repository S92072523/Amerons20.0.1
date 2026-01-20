using System;

namespace EcomBackend.Domain.Entities.Catalog
{
    public class Category
    {
        public Guid CategoryId { get; set; }
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
        // Optional menu title used for navigation grouping
        public string? Title { get; set; }
        public Guid? ParentCategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
