using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductTagsRepository : IProductTagsRepository
    {
        private readonly string _cs;
        public ProductTagsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductTag>> GetAsync()
        {
            const string sql = @"
                SELECT pt.ProductTagId,
                       pt.ProductId,
                       p.Name AS ProductName,
                       pt.TagCode,
                       pt.TagLabel,
                       pt.DisplayOrder,
                       pt.IsActive
                FROM Catalog.ProductTags pt
                INNER JOIN Catalog.Products p ON p.ProductId = pt.ProductId
                ORDER BY p.Name, pt.DisplayOrder";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductTag>(sql);
        }

        public async Task<ProductTag> CreateAsync(ProductTag tag)
        {
            const string sql = @"
                INSERT INTO Catalog.ProductTags (ProductTagId, ProductId, TagCode, TagLabel, DisplayOrder, IsActive)
                OUTPUT INSERTED.*
                VALUES (@ProductTagId, @ProductId, @TagCode, @TagLabel, @DisplayOrder, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductTag>(sql, tag);
        }

        public async Task<ProductTag?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ProductTagId, ProductId, TagCode, TagLabel, DisplayOrder, IsActive
                FROM Catalog.ProductTags
                WHERE ProductTagId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductTag>(sql, new { id });
        }

        public async Task<ProductTag?> UpdateAsync(ProductTag tag)
        {
            const string sql = @"
                UPDATE Catalog.ProductTags
                SET ProductId = @ProductId,
                    TagCode = @TagCode,
                    TagLabel = @TagLabel,
                    DisplayOrder = @DisplayOrder,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ProductTagId = @ProductTagId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductTag>(sql, tag);
        }
    }
}
