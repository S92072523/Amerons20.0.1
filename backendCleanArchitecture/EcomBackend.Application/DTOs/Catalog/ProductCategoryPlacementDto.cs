using System;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class ProductCategoryPlacementDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
        public bool IsPrimary { get; set; }
        public int? RowNumber { get; set; }
        public int? ColumnNumber { get; set; }
        public int? DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
