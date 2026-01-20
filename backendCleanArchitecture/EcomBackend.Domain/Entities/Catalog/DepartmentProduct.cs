using System;
using System.Collections.Generic;

namespace EcomBackend.Domain.Entities.Catalog
{
    /// <summary>
    /// Read model for displaying department/category products in the storefront.
    /// </summary>
    public class DepartmentProduct
    {
        public Guid ProductId { get; set; }
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; } = "";
        public string DepartmentSlug { get; set; } = "";
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public string CategorySlug { get; set; } = "";
        public int RowNumber { get; set; }
        public int ColumnNumber { get; set; }
        public int DisplayOrder { get; set; }
        public string Name { get; set; } = "";
        public string Slug { get; set; } = "";
        public string? Description { get; set; }
        public string? Warranty { get; set; }
        public string? Tags { get; set; }
        public string? ImageUrl { get; set; }
        public int Options { get; set; }
        public string? FinishOptions { get; set; }
        public string? SizeOptions { get; set; }
        public string? Swatches { get; set; }
        public string? SwatchImages { get; set; }
        public string? SwatchHoverImages { get; set; }
        public int Quantity { get; set; }
        public string? Dimensions { get; set; }
        public string? Material { get; set; }
        public string? SKU { get; set; }
        public string? Price { get; set; }
        public string? CompareAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<DepartmentVariant> Variants { get; set; } = new();
    }

    public class DepartmentVariant
    {
        public Guid ProductVariantId { get; set; }
        public Guid ProductId { get; set; }
        public string? SKU { get; set; }
        public string? ColorName { get; set; }
        public string? ColorHex { get; set; }
        public string? FinishOptions { get; set; }
        public string? Size { get; set; }
        public string? Material { get; set; }
        public decimal? Price { get; set; }
        public decimal? CompareAt { get; set; }
        public int StockQty { get; set; }
        public decimal? WidthIn { get; set; }
        public decimal? DepthIn { get; set; }
        public decimal? HeightIn { get; set; }
        public string? OptionJson { get; set; }
        public List<ProductMediaAsset> Media { get; set; } = new();
    }

    public class ProductMediaAsset
    {
        public Guid ProductMediaId { get; set; }
        public Guid? ProductId { get; set; }
        public Guid? ProductVariantId { get; set; }
        public string MediaType { get; set; } = "";
        public string Url { get; set; } = "";
        public int SortOrder { get; set; }
    }
}
