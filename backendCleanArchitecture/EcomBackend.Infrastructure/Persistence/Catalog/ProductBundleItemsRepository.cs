using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductBundleItemsRepository : IProductBundleItemsRepository
    {
        private readonly string _cs;
        public ProductBundleItemsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductBundleItem>> GetAsync()
        {
            const string sql = @"
                SELECT bi.ProductBundleId,
                       pb.Name AS BundleName,
                       bi.ProductVariantId,
                       pv.Sku AS VariantSku,
                       p.Name AS ProductName,
                       bi.Quantity,
                       bi.IsActive
                FROM Catalog.ProductBundleItems bi
                INNER JOIN Catalog.ProductBundles pb ON pb.ProductBundleId = bi.ProductBundleId
                INNER JOIN Catalog.ProductVariants pv ON pv.ProductVariantId = bi.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = pv.ProductId
                ORDER BY pb.Name, pv.Sku";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductBundleItem>(sql);
        }

        public async Task<ProductBundleItem> CreateAsync(ProductBundleItem item)
        {
            const string sql = @"
                INSERT INTO Catalog.ProductBundleItems (ProductBundleId, ProductVariantId, Quantity, IsActive)
                VALUES (@ProductBundleId, @ProductVariantId, @Quantity, @IsActive);

                SELECT bi.ProductBundleId,
                       pb.Name AS BundleName,
                       bi.ProductVariantId,
                       pv.Sku AS VariantSku,
                       p.Name AS ProductName,
                       bi.Quantity,
                       bi.IsActive
                FROM Catalog.ProductBundleItems bi
                INNER JOIN Catalog.ProductBundles pb ON pb.ProductBundleId = bi.ProductBundleId
                INNER JOIN Catalog.ProductVariants pv ON pv.ProductVariantId = bi.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = pv.ProductId
                WHERE bi.ProductBundleId = @ProductBundleId AND bi.ProductVariantId = @ProductVariantId";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductBundleItem>(sql, item);
        }

        public async Task<ProductBundleItem?> GetByIdAsync(Guid productBundleId, Guid productVariantId)
        {
            const string sql = @"
                SELECT ProductBundleId, ProductVariantId, Quantity, IsActive
                FROM Catalog.ProductBundleItems
                WHERE ProductBundleId = @productBundleId AND ProductVariantId = @productVariantId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductBundleItem>(sql, new { productBundleId, productVariantId });
        }

        public async Task<ProductBundleItem?> UpdateAsync(ProductBundleItem item)
        {
            const string sql = @"
                UPDATE Catalog.ProductBundleItems
                SET Quantity = @Quantity,
                    IsActive = @IsActive
                OUTPUT INSERTED.ProductBundleId, INSERTED.ProductVariantId, INSERTED.Quantity, INSERTED.IsActive
                WHERE ProductBundleId = @ProductBundleId AND ProductVariantId = @ProductVariantId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductBundleItem>(sql, item);
        }
    }
}
