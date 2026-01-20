using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductMediaRepository : IProductMediaRepository
    {
        private readonly string _cs;
        public ProductMediaRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductMedia>> GetAsync()
        {
            const string sql = @"
                SELECT pm.ProductMediaId,
                       pm.ProductId,
                       p.Name AS ProductName,
                       pm.ProductVariantId,
                       v.Sku AS VariantSku,
                       pm.MediaType,
                       pm.Url,
                       pm.AltText,
                       pm.SortOrder,
                       pm.IsActive
                FROM Catalog.ProductMedia pm
                LEFT JOIN Catalog.Products p ON p.ProductId = pm.ProductId
                LEFT JOIN Catalog.ProductVariants v ON v.ProductVariantId = pm.ProductVariantId
                ORDER BY p.Name, pm.SortOrder";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductMedia>(sql);
        }

        public async Task<ProductMedia> CreateAsync(ProductMedia media)
        {
            const string sql = @"
                INSERT INTO Catalog.ProductMedia (ProductMediaId, ProductId, ProductVariantId, MediaType, Url, AltText, SortOrder, IsActive)
                OUTPUT INSERTED.*
                VALUES (@ProductMediaId, @ProductId, @ProductVariantId, @MediaType, @Url, @AltText, @SortOrder, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductMedia>(sql, media);
        }

        public async Task<ProductMedia?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ProductMediaId, ProductId, ProductVariantId, MediaType, Url, AltText, SortOrder, IsActive
                FROM Catalog.ProductMedia
                WHERE ProductMediaId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductMedia>(sql, new { id });
        }

        public async Task<ProductMedia?> UpdateAsync(ProductMedia media)
        {
            const string sql = @"
                UPDATE Catalog.ProductMedia
                SET ProductId = @ProductId,
                    ProductVariantId = @ProductVariantId,
                    MediaType = @MediaType,
                    Url = @Url,
                    AltText = @AltText,
                    SortOrder = @SortOrder,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ProductMediaId = @ProductMediaId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductMedia>(sql, media);
        }
    }
}
