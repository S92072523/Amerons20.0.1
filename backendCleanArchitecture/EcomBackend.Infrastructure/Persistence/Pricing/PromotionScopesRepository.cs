using Dapper;
using EcomBackend.Application.Interfaces.Pricing;
using EcomBackend.Domain.Entities.Pricing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Pricing
{
    public class PromotionScopesRepository : IPromotionScopesRepository
    {
        private readonly string _cs;
        public PromotionScopesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<PromotionScope>> GetAsync()
        {
            const string sql = @"
                SELECT ps.PromotionScopeId,
                       ps.PromotionId,
                       pr.Code AS PromotionCode,
                       pr.Name AS PromotionName,
                       ps.ScopeType,
                       ps.ScopeReferenceId,
                       COALESCE(p.Name, c.Name, col.Name, seg.Name) AS ScopeReferenceName,
                       ps.IsActive
                FROM Pricing.PromotionScopes ps
                INNER JOIN Pricing.Promotions pr ON pr.PromotionId = ps.PromotionId
                LEFT JOIN Catalog.Products p ON ps.ScopeType = 'PRODUCT' AND p.ProductId = ps.ScopeReferenceId
                LEFT JOIN Catalog.Categories c ON ps.ScopeType = 'CATEGORY' AND c.CategoryId = ps.ScopeReferenceId
                LEFT JOIN Content.Collections col ON ps.ScopeType = 'COLLECTION' AND col.CollectionId = ps.ScopeReferenceId
                LEFT JOIN Marketing.CustomerSegments seg ON ps.ScopeType = 'CUSTOMER_SEGMENT' AND seg.CustomerSegmentId = ps.ScopeReferenceId
                ORDER BY pr.Name, ps.ScopeType";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<PromotionScope>(sql);
        }

        public async Task<PromotionScope> CreateAsync(PromotionScope scope)
        {
            const string sql = @"
                INSERT INTO Pricing.PromotionScopes (PromotionScopeId, PromotionId, ScopeType, ScopeReferenceId, IsActive)
                OUTPUT INSERTED.*
                VALUES (@PromotionScopeId, @PromotionId, @ScopeType, @ScopeReferenceId, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<PromotionScope>(sql, scope);
        }

        public async Task<PromotionScope?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT PromotionScopeId, PromotionId, ScopeType, ScopeReferenceId, IsActive
                FROM Pricing.PromotionScopes
                WHERE PromotionScopeId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<PromotionScope>(sql, new { id });
        }

        public async Task<PromotionScope?> UpdateAsync(PromotionScope scope)
        {
            const string sql = @"
                UPDATE Pricing.PromotionScopes
                SET PromotionId = @PromotionId,
                    ScopeType = @ScopeType,
                    ScopeReferenceId = @ScopeReferenceId,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE PromotionScopeId = @PromotionScopeId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<PromotionScope>(sql, scope);
        }
    }
}
