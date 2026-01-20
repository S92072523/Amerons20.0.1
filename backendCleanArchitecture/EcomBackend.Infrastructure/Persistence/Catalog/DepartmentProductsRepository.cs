using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class DepartmentProductsRepository : IDepartmentProductsRepository
    {
        private readonly string _cs;
        public DepartmentProductsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<DepartmentProduct>> GetAsync(string? departmentKey = null)
        {
            var normalizedKey = NormalizeKey(departmentKey);

            await using var conn = new SqlConnection(_cs);

            var products = (await conn.QueryAsync<ProductRow>(ProductsSql, new { DepartmentKey = normalizedKey })).AsList();
            if (products.Count == 0) return Enumerable.Empty<DepartmentProduct>();

            var productIds = products.Select(p => p.ProductId).Distinct().ToArray();
            var variants = (await conn.QueryAsync<VariantRow>(VariantsSql, new { ProductIds = productIds })).AsList();
            var variantIds = variants.Select(v => v.ProductVariantId).Distinct().ToArray();

            var media = (await conn.QueryAsync<MediaRow>(MediaSql, new { ProductIds = productIds, VariantIds = variantIds, VariantCount = variantIds.Length })).AsList();
            var tags = (await conn.QueryAsync<TagRow>(TagsSql, new { ProductIds = productIds })).AsList();
            var attributes = (await conn.QueryAsync<AttributeRow>(AttributesSql, new { ProductIds = productIds, VariantIds = variantIds, VariantCount = variantIds.Length })).AsList();

            var stockLookup = variantIds.Length == 0
                ? new Dictionary<Guid, int>()
                : (await conn.QueryAsync<StockRow>(StockSql, new { VariantIds = variantIds }))
                    .ToDictionary(s => s.ProductVariantId, s => s.AvailableQuantity);

            return products.Select(p => MapProduct(p, variants, media, tags, attributes, stockLookup));
        }

        public async Task<DepartmentProduct?> GetByIdAsync(Guid productId)
        {
            await using var conn = new SqlConnection(_cs);

            var product = await conn.QueryFirstOrDefaultAsync<ProductRow>(ProductByIdSql, new { ProductId = productId });
            if (product == null) return null;

            var variants = (await conn.QueryAsync<VariantRow>(VariantsSqlSingle, new { ProductId = productId })).AsList();
            var variantIds = variants.Select(v => v.ProductVariantId).Distinct().ToArray();

            var media = (await conn.QueryAsync<MediaRow>(MediaSqlSingle, new { ProductId = productId, VariantIds = variantIds, VariantCount = variantIds.Length })).AsList();
            var tags = (await conn.QueryAsync<TagRow>(TagsSqlSingle, new { ProductId = productId })).AsList();
            var attributes = (await conn.QueryAsync<AttributeRow>(AttributesSqlSingle, new { ProductId = productId, VariantIds = variantIds, VariantCount = variantIds.Length })).AsList();

            var stockLookup = variantIds.Length == 0
                ? new Dictionary<Guid, int>()
                : (await conn.QueryAsync<StockRow>(StockSql, new { VariantIds = variantIds }))
                    .ToDictionary(s => s.ProductVariantId, s => s.AvailableQuantity);

            return MapProduct(product, variants, media, tags, attributes, stockLookup);
        }

        private static DepartmentProduct MapProduct(
            ProductRow product,
            IEnumerable<VariantRow> variants,
            IEnumerable<MediaRow> media,
            IEnumerable<TagRow> tags,
            IEnumerable<AttributeRow> attributes,
            IDictionary<Guid, int> stockLookup)
        {
            var productVariants = variants.Where(v => v.ProductId == product.ProductId).ToList();
            var primaryVariant = productVariants.FirstOrDefault();

            var productMedia = media.Where(m => m.ProductId == product.ProductId && m.ProductVariantId == null)
                                    .OrderBy(m => m.SortOrder)
                                    .ToList();

            var swatches = productVariants
                .Select(v => string.IsNullOrWhiteSpace(v.ColorHex) ? v.ColorName : v.ColorHex)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var swatchImages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var swatchHoverImages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var variant in productVariants)
            {
                var colorKey = string.IsNullOrWhiteSpace(variant.ColorHex) ? variant.ColorName : variant.ColorHex;
                if (string.IsNullOrWhiteSpace(colorKey)) continue;

                var vMedia = media.Where(m => m.ProductVariantId == variant.ProductVariantId)
                                  .OrderBy(m => m.SortOrder)
                                  .ToList();

                var mainImage = vMedia.FirstOrDefault();
                var hoverImage = vMedia.Skip(1).FirstOrDefault();

                if (mainImage != null && !swatchImages.ContainsKey(colorKey))
                {
                    swatchImages[colorKey] = mainImage.Url;
                }

                if (hoverImage != null && !swatchHoverImages.ContainsKey(colorKey))
                {
                    swatchHoverImages[colorKey] = hoverImage.Url;
                }
            }

            var primaryImages = primaryVariant == null
                ? productMedia
                : media.Where(m => m.ProductVariantId == primaryVariant.ProductVariantId)
                       .OrderBy(m => m.SortOrder)
                       .DefaultIfEmpty()
                       .ToList();

            var primaryImage = primaryImages.FirstOrDefault() ?? productMedia.FirstOrDefault();

            var material = ResolveMaterial(attributes, primaryVariant?.ProductVariantId, product.ProductId);
            var sizeOption = primaryVariant?.Size;
            if (string.IsNullOrWhiteSpace(sizeOption))
            {
                sizeOption = ResolveAttribute(attributes, "SEATING_CAPACITY", primaryVariant?.ProductVariantId, product.ProductId);
            }

            var warranty = string.IsNullOrWhiteSpace(product.WarrantyDescription) ? product.CollectionName : product.WarrantyDescription;

            var tagLabels = tags.Where(t => t.ProductId == product.ProductId)
                                .OrderBy(t => t.DisplayOrder)
                                .Select(t => t.TagLabel)
                                .ToList();

            var quantity = primaryVariant != null && stockLookup.TryGetValue(primaryVariant.ProductVariantId, out var q) ? q : 0;

            var formattedDimensions = FormatDimensions(primaryVariant);

            var result = new DepartmentProduct
            {
                ProductId = product.ProductId,
                DepartmentId = product.DepartmentId,
                DepartmentName = product.DepartmentName,
                DepartmentSlug = product.DepartmentSlug,
                CategoryId = product.CategoryId,
                CategoryName = product.CategoryName,
                CategorySlug = product.CategorySlug,
                RowNumber = product.RowNumber,
                ColumnNumber = product.ColumnNumber,
                DisplayOrder = product.DisplayOrder,
                Name = product.Name,
                Slug = product.Slug,
                Description = product.Description,
                Warranty = warranty,
                Tags = tagLabels.Count > 0 ? string.Join(",", tagLabels) : null,
                ImageUrl = primaryImage?.Url,
                Options = productVariants.Count,
                FinishOptions = primaryVariant?.FinishOptions,
                SizeOptions = sizeOption,
                Swatches = swatches.Count > 0 ? string.Join(",", swatches) : null,
                SwatchImages = swatchImages.Count > 0 ? JsonSerializer.Serialize(swatchImages) : null,
                SwatchHoverImages = swatchHoverImages.Count > 0 ? JsonSerializer.Serialize(swatchHoverImages) : null,
                Quantity = quantity,
                Dimensions = formattedDimensions,
                Material = material,
                SKU = primaryVariant?.SKU,
                Price = primaryVariant?.Price?.ToString("0.##"),
                CompareAt = primaryVariant?.CompareAt?.ToString("0.##"),
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                Variants = productVariants.Select(v => MapVariant(v, media, stockLookup)).ToList()
            };

            return result;
        }

        private static DepartmentVariant MapVariant(VariantRow variant, IEnumerable<MediaRow> media, IDictionary<Guid, int> stockLookup)
        {
            var vMedia = media.Where(m => m.ProductVariantId == variant.ProductVariantId)
                              .OrderBy(m => m.SortOrder)
                              .Select(m => new ProductMediaAsset
                              {
                                  ProductMediaId = m.ProductMediaId,
                                  ProductId = m.ProductId,
                                  ProductVariantId = m.ProductVariantId,
                                  MediaType = m.MediaType,
                                  Url = m.Url,
                                  SortOrder = m.SortOrder
                              })
                              .ToList();

            stockLookup.TryGetValue(variant.ProductVariantId, out var qty);

            return new DepartmentVariant
            {
                ProductVariantId = variant.ProductVariantId,
                ProductId = variant.ProductId,
                SKU = variant.SKU,
                ColorName = variant.ColorName,
                ColorHex = variant.ColorHex,
                FinishOptions = variant.FinishOptions,
                Size = variant.Size,
                Material = variant.Material,
                Price = variant.Price,
                CompareAt = variant.CompareAt,
                StockQty = qty,
                WidthIn = variant.WidthIn,
                DepthIn = variant.DepthIn,
                HeightIn = variant.HeightIn,
                OptionJson = variant.OptionJson,
                Media = vMedia
            };
        }

        private static string? ResolveMaterial(IEnumerable<AttributeRow> attributes, Guid? variantId, Guid productId) =>
            ResolveAttribute(attributes, "MATERIAL", variantId, productId);

        private static string? ResolveAttribute(IEnumerable<AttributeRow> attributes, string code, Guid? variantId, Guid productId)
        {
            var variantValue = attributes.FirstOrDefault(a =>
                a.ProductVariantId == variantId && string.Equals(a.Code, code, StringComparison.OrdinalIgnoreCase));
            if (variantValue != null) return variantValue.ValueText ?? variantValue.ValueNumber?.ToString();

            var productValue = attributes.FirstOrDefault(a =>
                a.ProductVariantId == null && a.ProductId == productId && string.Equals(a.Code, code, StringComparison.OrdinalIgnoreCase));

            return productValue?.ValueText ?? productValue?.ValueNumber?.ToString();
        }

        private static string? FormatDimensions(VariantRow? variant)
        {
            if (variant == null) return null;

            if (variant.WidthIn.HasValue && variant.DepthIn.HasValue && variant.HeightIn.HasValue)
            {
                return $"{variant.WidthIn:0.##}\" W x {variant.DepthIn:0.##}\" D x {variant.HeightIn:0.##}\" H";
            }

            if (variant.WidthIn.HasValue && variant.DepthIn.HasValue)
            {
                return $"{variant.WidthIn:0.##}\" W x {variant.DepthIn:0.##}\" D";
            }

            return null;
        }

        private static string? NormalizeKey(string? key) =>
            string.IsNullOrWhiteSpace(key) ? null : key.Trim().ToLowerInvariant();

        private const string ProductsSql = @"
SELECT
    p.ProductId,
    p.Slug,
    p.Name,
    p.Description,
    p.CollectionName,
    p.WarrantyDescription,
    p.CreatedAt,
    p.UpdatedAt,
    pc.RowNumber,
    pc.ColumnNumber,
    pc.DisplayOrder,
    cat.CategoryId,
    cat.Name AS CategoryName,
    cat.Slug AS CategorySlug,
    d.DepartmentId,
    d.Name AS DepartmentName,
    d.Slug AS DepartmentSlug
FROM Catalog.Products p
JOIN Catalog.ProductCategories pc ON pc.ProductId = p.ProductId
JOIN Catalog.Categories cat ON cat.CategoryId = pc.CategoryId
JOIN Catalog.Departments d ON d.DepartmentId = cat.DepartmentId
WHERE p.Status = 'ACTIVE'
    AND pc.IsActive = 1
    AND cat.IsActive = 1
    AND (@DepartmentKey IS NULL OR LOWER(d.Slug) = @DepartmentKey OR LOWER(d.Name) = @DepartmentKey)
ORDER BY d.DisplayOrder, cat.DisplayOrder, pc.DisplayOrder, pc.RowNumber, pc.ColumnNumber, p.Name";

        private const string ProductByIdSql = @"
SELECT
    p.ProductId,
    p.Slug,
    p.Name,
    p.Description,
    p.CollectionName,
    p.WarrantyDescription,
    p.CreatedAt,
    p.UpdatedAt,
    pc.RowNumber,
    pc.ColumnNumber,
    pc.DisplayOrder,
    cat.CategoryId,
    cat.Name AS CategoryName,
    cat.Slug AS CategorySlug,
    d.DepartmentId,
    d.Name AS DepartmentName,
    d.Slug AS DepartmentSlug
FROM Catalog.Products p
JOIN Catalog.ProductCategories pc ON pc.ProductId = p.ProductId
JOIN Catalog.Categories cat ON cat.CategoryId = pc.CategoryId
JOIN Catalog.Departments d ON d.DepartmentId = cat.DepartmentId
WHERE p.Status = 'ACTIVE' AND p.ProductId = @ProductId
    AND pc.IsActive = 1
    AND cat.IsActive = 1";

        private const string VariantsSql = @"
SELECT
    v.ProductVariantId,
    v.ProductId,
    v.Sku,
    v.ColorName,
    v.ColorHex,
    v.FinishOptions,
    v.OptionJson,
    v.WidthIn,
    v.DepthIn,
    v.HeightIn,
    price.UnitPrice AS Price,
    price.CompareAtPrice AS CompareAt,
    v.Status,
    v.MadeToOrder,
    v.LeadTimeDays,
    v.WeightLb
FROM Catalog.ProductVariants v
OUTER APPLY (
    SELECT TOP 1 pli.UnitPrice, pli.CompareAtPrice
    FROM Pricing.PriceListItems pli
    JOIN Pricing.PriceLists pl ON pl.PriceListId = pli.PriceListId
    WHERE pli.ProductVariantId = v.ProductVariantId
    ORDER BY pl.IsDefault DESC, pl.ValidFrom DESC
) price
WHERE v.ProductId IN @ProductIds AND v.Status = 'ACTIVE'";

        private const string VariantsSqlSingle = @"
SELECT
    v.ProductVariantId,
    v.ProductId,
    v.Sku,
    v.ColorName,
    v.ColorHex,
    v.FinishOptions,
    v.OptionJson,
    v.WidthIn,
    v.DepthIn,
    v.HeightIn,
    price.UnitPrice AS Price,
    price.CompareAtPrice AS CompareAt,
    v.Status,
    v.MadeToOrder,
    v.LeadTimeDays,
    v.WeightLb
FROM Catalog.ProductVariants v
OUTER APPLY (
    SELECT TOP 1 pli.UnitPrice, pli.CompareAtPrice
    FROM Pricing.PriceListItems pli
    JOIN Pricing.PriceLists pl ON pl.PriceListId = pli.PriceListId
    WHERE pli.ProductVariantId = v.ProductVariantId
    ORDER BY pl.IsDefault DESC, pl.ValidFrom DESC
) price
WHERE v.ProductId = @ProductId AND v.Status = 'ACTIVE'";

        private const string MediaSql = @"
SELECT
    pm.ProductMediaId,
    pm.ProductId,
    pm.ProductVariantId,
    pm.MediaType,
    pm.Url,
    pm.SortOrder
FROM Catalog.ProductMedia pm
WHERE (pm.ProductId IN @ProductIds)
   OR (@VariantCount > 0 AND pm.ProductVariantId IN @VariantIds)";

        private const string MediaSqlSingle = @"
SELECT
    pm.ProductMediaId,
    pm.ProductId,
    pm.ProductVariantId,
    pm.MediaType,
    pm.Url,
    pm.SortOrder
FROM Catalog.ProductMedia pm
WHERE pm.ProductId = @ProductId
   OR (@VariantCount > 0 AND pm.ProductVariantId IN @VariantIds)";

        private const string TagsSql = @"
SELECT ProductId, TagLabel, TagCode, DisplayOrder
FROM Catalog.ProductTags
WHERE ProductId IN @ProductIds";

        private const string TagsSqlSingle = @"
SELECT ProductId, TagLabel, TagCode, DisplayOrder
FROM Catalog.ProductTags
WHERE ProductId = @ProductId";

        private const string AttributesSql = @"
SELECT
    pav.ProductId,
    pav.ProductVariantId,
    pad.Code,
    pad.Name,
    pav.ValueText,
    pav.ValueNumber,
    pav.ValueBIT,
    pav.ValueDate
FROM Catalog.ProductAttributeValues pav
JOIN Catalog.ProductAttributeDefinitions pad ON pad.ProductAttributeDefinitionId = pav.ProductAttributeDefinitionId
WHERE pad.Code IN ('MATERIAL','SEATING_CAPACITY','INDOOR_OUTDOOR')
  AND (pav.ProductId IN @ProductIds OR (@VariantCount > 0 AND pav.ProductVariantId IN @VariantIds))";

        private const string AttributesSqlSingle = @"
SELECT
    pav.ProductId,
    pav.ProductVariantId,
    pad.Code,
    pad.Name,
    pav.ValueText,
    pav.ValueNumber,
    pav.ValueBIT,
    pav.ValueDate
FROM Catalog.ProductAttributeValues pav
JOIN Catalog.ProductAttributeDefinitions pad ON pad.ProductAttributeDefinitionId = pav.ProductAttributeDefinitionId
WHERE pad.Code IN ('MATERIAL','SEATING_CAPACITY','INDOOR_OUTDOOR')
  AND (pav.ProductId = @ProductId OR (@VariantCount > 0 AND pav.ProductVariantId IN @VariantIds))";

        private const string StockSql = @"
SELECT ProductVariantId, SUM(OnHandQuantity - ReservedQuantity) AS AvailableQuantity
FROM Inventory.StockItems
WHERE ProductVariantId IN @VariantIds
GROUP BY ProductVariantId";

        private class ProductRow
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
            public string? CollectionName { get; set; }
            public string? WarrantyDescription { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set; }
        }

        private class VariantRow
        {
            public Guid ProductVariantId { get; set; }
            public Guid ProductId { get; set; }
            public string? SKU { get; set; }
            public string? ColorName { get; set; }
            public string? ColorHex { get; set; }
            public string? FinishOptions { get; set; }
            public string? Size { get; set; }
            public string? Material { get; set; }
            public decimal? WidthIn { get; set; }
            public decimal? DepthIn { get; set; }
            public decimal? HeightIn { get; set; }
            public string? OptionJson { get; set; }
            public decimal? Price { get; set; }
            public decimal? CompareAt { get; set; }
        }

        private class MediaRow
        {
            public Guid ProductMediaId { get; set; }
            public Guid? ProductId { get; set; }
            public Guid? ProductVariantId { get; set; }
            public string MediaType { get; set; } = "";
            public string Url { get; set; } = "";
            public int SortOrder { get; set; }
        }

        private class TagRow
        {
            public Guid ProductId { get; set; }
            public string TagLabel { get; set; } = "";
            public string TagCode { get; set; } = "";
            public int DisplayOrder { get; set; }
        }

        private class AttributeRow
        {
            public Guid? ProductId { get; set; }
            public Guid? ProductVariantId { get; set; }
            public string Code { get; set; } = "";
            public string Name { get; set; } = "";
            public string? ValueText { get; set; }
            public decimal? ValueNumber { get; set; }
            public bool? ValueBIT { get; set; }
            public DateTime? ValueDate { get; set; }
        }

        private class StockRow
        {
            public Guid ProductVariantId { get; set; }
            public int AvailableQuantity { get; set; }
        }

        public Task<DepartmentProduct> CreateAsync(DepartmentProduct departmentProduct)
        {
            throw new NotSupportedException("DepartmentProduct is a read-only aggregate. Use ProductsRepository to create products.");
        }

        public Task<DepartmentProduct?> UpdateAsync(DepartmentProduct departmentProduct)
        {
            throw new NotSupportedException("DepartmentProduct is a read-only aggregate. Use ProductsRepository to update products.");
        }
    }
}
