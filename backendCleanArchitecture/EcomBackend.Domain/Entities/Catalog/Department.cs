using System;

namespace EcomBackend.Domain.Entities.Catalog
{
    public class Department
    {
        public Guid DepartmentId { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
