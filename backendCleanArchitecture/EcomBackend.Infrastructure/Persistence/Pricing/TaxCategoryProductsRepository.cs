using Dapper;
using EcomBackend.Application.Interfaces.Pricing;
using EcomBackend.Domain.Entities.Pricing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Pricing
{
    public class TaxCategoryProductsRepository : ITaxCategoryProductsRepository
    {
        private readonly string _cs;
        public TaxCategoryProductsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<TaxCategoryProduct>> GetAsync()
        {
            const string sql = @"
                SELECT tc.TaxCategoryId,
                       tc.Code AS TaxCategoryCode,
                       tc.Description AS TaxCategoryDescription,
                       p.ProductId,
                       p.Name AS ProductName,
                       p.SkuRoot,
                       p.Status,
                       p.CountryOfOriginCode,
                       p.IsActive AS ProductIsActive
                FROM Catalog.Products p
                LEFT JOIN Pricing.TaxCategories tc ON tc.TaxCategoryId = p.TaxCategoryId
                WHERE p.TaxCategoryId IS NOT NULL
                ORDER BY tc.Code, p.Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<TaxCategoryProduct>(sql);
        }

        public async Task<TaxCategoryProduct?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT tc.TaxCategoryId,
                       tc.Code AS TaxCategoryCode,
                       tc.Description AS TaxCategoryDescription,
                       p.ProductId,
                       p.Name AS ProductName,
                       p.SkuRoot,
                       p.Status,
                       p.CountryOfOriginCode,
                       p.IsActive AS ProductIsActive
                FROM Catalog.Products p
                LEFT JOIN Pricing.TaxCategories tc ON tc.TaxCategoryId = p.TaxCategoryId
                WHERE p.ProductId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<TaxCategoryProduct>(sql, new { id });
        }

        public async Task<TaxCategoryProduct> CreateAsync(TaxCategoryProduct taxCategoryProduct)
        {
            // This updates a product's TaxCategoryId
            const string sql = @"
                UPDATE Catalog.Products
                SET TaxCategoryId = @TaxCategoryId
                WHERE ProductId = @ProductId;
                SELECT tc.TaxCategoryId,
                       tc.Code AS TaxCategoryCode,
                       tc.Description AS TaxCategoryDescription,
                       p.ProductId,
                       p.Name AS ProductName,
                       p.SkuRoot,
                       p.Status,
                       p.CountryOfOriginCode,
                       p.IsActive AS ProductIsActive
                FROM Catalog.Products p
                LEFT JOIN Pricing.TaxCategories tc ON tc.TaxCategoryId = p.TaxCategoryId
                WHERE p.ProductId = @ProductId";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<TaxCategoryProduct>(sql, taxCategoryProduct);
        }

        public async Task<TaxCategoryProduct?> UpdateAsync(TaxCategoryProduct taxCategoryProduct)
        {
            // This updates a product's TaxCategoryId
            const string sql = @"
                UPDATE Catalog.Products
                SET TaxCategoryId = @TaxCategoryId
                WHERE ProductId = @ProductId;
                SELECT tc.TaxCategoryId,
                       tc.Code AS TaxCategoryCode,
                       tc.Description AS TaxCategoryDescription,
                       p.ProductId,
                       p.Name AS ProductName,
                       p.SkuRoot,
                       p.Status,
                       p.CountryOfOriginCode,
                       p.IsActive AS ProductIsActive
                FROM Catalog.Products p
                LEFT JOIN Pricing.TaxCategories tc ON tc.TaxCategoryId = p.TaxCategoryId
                WHERE p.ProductId = @ProductId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<TaxCategoryProduct>(sql, taxCategoryProduct);
        }
    }
}
