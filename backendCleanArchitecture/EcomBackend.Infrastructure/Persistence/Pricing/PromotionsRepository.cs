using Dapper;
using EcomBackend.Application.Interfaces.Pricing;
using EcomBackend.Domain.Entities.Pricing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Pricing
{
    public class PromotionsRepository : IPromotionsRepository
    {
        private readonly string _cs;
        public PromotionsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Promotion>> GetAsync()
        {
            const string sql = @"
                SELECT PromotionId,
                       Code,
                       Name,
                       PromotionType,
                       Value,
                       StartsAt,
                       EndsAt,
                       Stackable,
                       IsActive
                FROM Pricing.Promotions
                ORDER BY StartsAt DESC, Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Promotion>(sql);
        }

        public async Task<Promotion> CreateAsync(Promotion promotion)
        {
            const string sql = @"
                INSERT INTO Pricing.Promotions (PromotionId, Code, Name, PromotionType, Value, StartsAt, EndsAt, Stackable, IsActive)
                OUTPUT INSERTED.PromotionId, INSERTED.Code, INSERTED.Name, INSERTED.PromotionType, INSERTED.Value, INSERTED.StartsAt, INSERTED.EndsAt, INSERTED.Stackable, INSERTED.IsActive
                VALUES (@PromotionId, @Code, @Name, @PromotionType, @Value, @StartsAt, @EndsAt, @Stackable, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Promotion>(sql, promotion);
        }

        public async Task<Promotion?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT PromotionId, Code, Name, PromotionType, Value, StartsAt, EndsAt, Stackable, IsActive
                FROM Pricing.Promotions
                WHERE PromotionId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Promotion>(sql, new { id });
        }

        public async Task<Promotion?> UpdateAsync(Promotion promotion)
        {
            const string sql = @"
                UPDATE Pricing.Promotions
                SET Code = @Code,
                    Name = @Name,
                    PromotionType = @PromotionType,
                    Value = @Value,
                    StartsAt = @StartsAt,
                    EndsAt = @EndsAt,
                    Stackable = @Stackable,
                    IsActive = @IsActive
                OUTPUT INSERTED.PromotionId, INSERTED.Code, INSERTED.Name, INSERTED.PromotionType, INSERTED.Value, INSERTED.StartsAt, INSERTED.EndsAt, INSERTED.Stackable, INSERTED.IsActive
                WHERE PromotionId = @PromotionId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Promotion>(sql, promotion);
        }
    }
}
