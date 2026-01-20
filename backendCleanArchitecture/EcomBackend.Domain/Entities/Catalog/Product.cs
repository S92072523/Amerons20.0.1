using System;

namespace EcomBackend.Domain.Entities.Catalog
{
    public class Product
    {
        public Guid ProductId { get; set; }
        public string SkuRoot { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? CollectionName { get; set; }
        public string? WarrantyDescription { get; set; }
        public Guid? TaxCategoryId { get; set; }
        public string? TaxCategoryCode { get; set; }  // Resolved from TaxCategories
        public string? FreightClass { get; set; }
        public string Status { get; set; } = null!;
        public string? HsCode { get; set; }
        public string CountryOfOriginCode { get; set; } = null!;
        public string UnitOfMeasure { get; set; } = null!;
        public Guid? ProductTypeId { get; set; }
        public string? ProductTypeName { get; set; }  // Resolved from ProductTypes
        public Guid? CategoryId { get; set; }
        public string? CategoryName { get; set; }  // Resolved from Categories (primary placement)
        public bool IsHazardousMaterial { get; set; }
        public bool IsPerishable { get; set; }
        public bool IsTemperatureControlled { get; set; }
        public bool IsFragile { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        // Property to hold the primary image URL (populated via join/subquery)
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
    }
}
