using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductsRepository : IProductsRepository
    {
        private readonly string _cs;
        public ProductsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Product>> GetAsync()
        {
            const string sql = @"
                SELECT p.ProductId,
                       p.SkuRoot,
                       p.Slug,
                       p.Name,
                       p.Description,
                       p.CollectionName,
                       p.WarrantyDescription,
                       p.TaxCategoryId,
                       tc.Code AS TaxCategoryCode,
                       p.FreightClass,
                       p.Status,
                       p.HsCode,
                       p.CountryOfOriginCode,
                       p.UnitOfMeasure,
                       p.ProductTypeId,
                       pt.Name AS ProductTypeName,
                       pcPrimary.CategoryId,
                       c.Name AS CategoryName,
                       p.IsHazardousMaterial,
                       p.IsPerishable,
                       p.IsTemperatureControlled,
                       p.IsFragile,
                       p.CreatedAt,
                       p.UpdatedAt,
                       p.IsActive,
                       (SELECT TOP 1 pm.Url 
                        FROM Catalog.ProductMedia pm 
                        WHERE pm.ProductId = p.ProductId 
                          AND pm.MediaType = 'IMAGE' 
                          AND pm.IsActive = 1 
                        ORDER BY pm.SortOrder) AS ImageUrl
                FROM Catalog.Products p
                LEFT JOIN Pricing.TaxCategories tc ON p.TaxCategoryId = tc.TaxCategoryId
                LEFT JOIN Catalog.ProductTypes pt ON p.ProductTypeId = pt.ProductTypeId
                OUTER APPLY (
                    SELECT TOP 1 pc.CategoryId
                    FROM Catalog.ProductCategories pc
                    WHERE pc.ProductId = p.ProductId AND pc.IsActive = 1
                    ORDER BY CASE WHEN pc.IsPrimary = 1 THEN 0 ELSE 1 END,
                             pc.DisplayOrder,
                             pc.CategoryId
                ) pcPrimary
                LEFT JOIN Catalog.Categories c ON c.CategoryId = pcPrimary.CategoryId
                ORDER BY p.Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Product>(sql);
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT p.ProductId,
                       p.SkuRoot,
                       p.Slug,
                       p.Name,
                       p.Description,
                       p.CollectionName,
                       p.WarrantyDescription,
                       p.TaxCategoryId,
                       p.FreightClass,
                       p.Status,
                       p.HsCode,
                       p.CountryOfOriginCode,
                       p.UnitOfMeasure,
                       p.ProductTypeId,
                       p.IsHazardousMaterial,
                       p.IsPerishable,
                       p.IsTemperatureControlled,
                       p.IsFragile,
                       p.CreatedAt,
                       p.UpdatedAt,
                       p.IsActive,
                       (SELECT TOP 1 pm.Url 
                        FROM Catalog.ProductMedia pm 
                        WHERE pm.ProductId = p.ProductId 
                          AND pm.MediaType = 'IMAGE' 
                          AND pm.IsActive = 1 
                        ORDER BY pm.SortOrder) AS ImageUrl
                FROM Catalog.Products p
                WHERE p.ProductId = @Id";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id });
        }

        public async Task<Product> CreateAsync(Product product)
        {
            const string sql = @"
                INSERT INTO Catalog.Products (ProductId, SkuRoot, Slug, Name, Description, CollectionName, 
                    WarrantyDescription, TaxCategoryId, FreightClass, Status, HsCode, CountryOfOriginCode, 
                    UnitOfMeasure, ProductTypeId, IsHazardousMaterial, IsPerishable, IsTemperatureControlled, 
                    IsFragile, CreatedAt, UpdatedAt, IsActive)
                OUTPUT INSERTED.ProductId, INSERTED.SkuRoot, INSERTED.Slug, INSERTED.Name, INSERTED.Status, INSERTED.IsActive
                VALUES (@ProductId, @SkuRoot, @Slug, @Name, @Description, @CollectionName, 
                    @WarrantyDescription, @TaxCategoryId, @FreightClass, @Status, @HsCode, @CountryOfOriginCode, 
                    @UnitOfMeasure, @ProductTypeId, @IsHazardousMaterial, @IsPerishable, @IsTemperatureControlled, 
                    @IsFragile, @CreatedAt, @UpdatedAt, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Product>(sql, product);
        }

        public async Task<Product?> UpdateAsync(Product product)
        {
            const string sql = @"
                UPDATE Catalog.Products
                SET SkuRoot = @SkuRoot,
                    Slug = @Slug,
                    Name = @Name,
                    Description = @Description,
                    CollectionName = @CollectionName,
                    WarrantyDescription = @WarrantyDescription,
                    TaxCategoryId = @TaxCategoryId,
                    FreightClass = @FreightClass,
                    Status = @Status,
                    HsCode = @HsCode,
                    CountryOfOriginCode = @CountryOfOriginCode,
                    UnitOfMeasure = @UnitOfMeasure,
                    ProductTypeId = @ProductTypeId,
                    IsHazardousMaterial = @IsHazardousMaterial,
                    IsPerishable = @IsPerishable,
                    IsTemperatureControlled = @IsTemperatureControlled,
                    IsFragile = @IsFragile,
                    UpdatedAt = @UpdatedAt,
                    IsActive = @IsActive
                OUTPUT INSERTED.ProductId, INSERTED.SkuRoot, INSERTED.Slug, INSERTED.Name, INSERTED.Status, INSERTED.IsActive, INSERTED.CreatedAt, INSERTED.UpdatedAt
                WHERE ProductId = @ProductId";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleOrDefaultAsync<Product>(sql, product);
        }
    }
}
