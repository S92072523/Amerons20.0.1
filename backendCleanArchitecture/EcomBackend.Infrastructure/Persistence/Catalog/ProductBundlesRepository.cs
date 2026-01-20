using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductBundlesRepository : IProductBundlesRepository
    {
        private readonly string _cs;
        public ProductBundlesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductBundle>> GetAsync()
        {
            const string sql = @"
                SELECT pb.ProductBundleId,
                       pb.ProductId,
                       p.Name AS ProductName,
                       pb.Name,
                       COALESCE(item_counts.ItemCount, 0) AS ItemCount,
                       pb.IsActive
                FROM Catalog.ProductBundles pb
                INNER JOIN Catalog.Products p ON p.ProductId = pb.ProductId
                OUTER APPLY (
                    SELECT COUNT(*) AS ItemCount
                    FROM Catalog.ProductBundleItems bi
                    WHERE bi.ProductBundleId = pb.ProductBundleId
                ) item_counts
                ORDER BY p.Name, pb.Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductBundle>(sql);
        }

        public async Task<ProductBundle> CreateAsync(ProductBundle bundle)
        {
            const string sql = @"
                INSERT INTO Catalog.ProductBundles (ProductBundleId, ProductId, Name, IsActive)
                OUTPUT INSERTED.*
                VALUES (@ProductBundleId, @ProductId, @Name, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductBundle>(sql, bundle);
        }

        public async Task<ProductBundle?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ProductBundleId, ProductId, Name, IsActive
                FROM Catalog.ProductBundles
                WHERE ProductBundleId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductBundle>(sql, new { id });
        }

        public async Task<ProductBundle?> UpdateAsync(ProductBundle bundle)
        {
            const string sql = @"
                UPDATE Catalog.ProductBundles
                SET ProductId = @ProductId,
                    Name = @Name,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ProductBundleId = @ProductBundleId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductBundle>(sql, bundle);
        }
    }
}
