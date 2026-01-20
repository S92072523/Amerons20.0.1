using Dapper;
using EcomBackend.Application.Interfaces.Operations;
using EcomBackend.Domain.Entities.Operations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Operations
{
    public class ProductRecallsRepository : IProductRecallsRepository
    {
        private readonly string _cs;
        public ProductRecallsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductRecall>> GetAsync()
        {
            const string sql = @"
                SELECT pr.ProductRecallId,
                       pr.RecallCode,
                       pr.Title,
                       pr.Description,
                       pr.ProductVariantId,
                       v.Sku AS VariantSku,
                       pr.LotId,
                       l.LotNumber,
                       pr.Status,
                       pr.InitiatedBy,
                       pr.InitiatedAt,
                       pr.ClosedAt,
                       pr.IsActive
                FROM Operations.ProductRecalls pr
                LEFT JOIN Catalog.ProductVariants v ON v.ProductVariantId = pr.ProductVariantId
                LEFT JOIN Inventory.Lots l ON l.LotId = pr.LotId
                ORDER BY pr.InitiatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductRecall>(sql);
        }

        public async Task<ProductRecall?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ProductRecallId, RecallCode, Title, Description, ProductVariantId, LotId, Status, InitiatedBy, InitiatedAt, ClosedAt, IsActive
                FROM Operations.ProductRecalls
                WHERE ProductRecallId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductRecall>(sql, new { id });
        }

        public async Task<ProductRecall> CreateAsync(ProductRecall productRecall)
        {
            const string sql = @"
                INSERT INTO Operations.ProductRecalls (ProductRecallId, RecallCode, Title, Description, ProductVariantId, LotId, Status, InitiatedBy, InitiatedAt, ClosedAt, IsActive)
                OUTPUT INSERTED.*
                VALUES (@ProductRecallId, @RecallCode, @Title, @Description, @ProductVariantId, @LotId, @Status, @InitiatedBy, @InitiatedAt, @ClosedAt, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductRecall>(sql, productRecall);
        }

        public async Task<ProductRecall?> UpdateAsync(ProductRecall productRecall)
        {
            const string sql = @"
                UPDATE Operations.ProductRecalls
                SET RecallCode = @RecallCode,
                    Title = @Title,
                    Description = @Description,
                    ProductVariantId = @ProductVariantId,
                    LotId = @LotId,
                    Status = @Status,
                    InitiatedBy = @InitiatedBy,
                    InitiatedAt = @InitiatedAt,
                    ClosedAt = @ClosedAt,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ProductRecallId = @ProductRecallId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductRecall>(sql, productRecall);
        }
    }
}
