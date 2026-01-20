using System;
using System.Collections.Generic;

namespace EcomBackend.Application.DTOs.Catalog
{
    public class DepartmentProductDto
    {
        public Guid Id { get; set; }                   
        public string DepartmentName { get; set; } = "";
        public string DepartmentSlug { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public string CategorySlug { get; set; } = "";
        public string Name { get; set; } = "";
        public string Slug { get; set; } = "";
        public string? SKU { get; set; }
        public string? Price { get; set; }
        public string? CompareAt { get; set; }
        public string? ImageUrl { get; set; }
        public int Options { get; set; }
        public string? FinishOptions { get; set; }
        public string? SizeOptions { get; set; }
        public string? Swatches { get; set; }
        public string? SwatchImages { get; set; }
        public string? SwatchHoverImages { get; set; }
        public int Quantity { get; set; }
        public string? Dimensions { get; set; }
        public string? Description { get; set; }
        public string? Material { get; set; }
        public string? Warranty { get; set; }
        public string? Tags { get; set; }
        public int RowNumber { get; set; }
        public int ColumnNumber { get; set; }
        public int DisplayOrder { get; set; }
        public List<DepartmentVariantDto> Variants { get; set; } = new();
    }

    public class DepartmentVariantDto
    {
        public Guid ProductVariantId { get; set; }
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
        public List<ProductMediaAssetDto> Media { get; set; } = new();
    }

    public class ProductMediaAssetDto
    {
        public Guid ProductMediaId { get; set; }
        public string MediaType { get; set; } = "";
        public string Url { get; set; } = "";
        public int SortOrder { get; set; }
    }
}
