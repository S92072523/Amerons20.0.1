using Dapper;
using EcomBackend.Application.Interfaces.Payments;
using EcomBackend.Domain.Entities.Payments;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Payments
{
    public class GiftCardsRepository : IGiftCardsRepository
    {
        private readonly string _cs;
        public GiftCardsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<GiftCard>> GetAsync()
        {
            const string sql = @"
                SELECT GiftCardId,
                       Code,
                       Balance,
                       CurrencyCode,
                       IsActive
                FROM Payments.GiftCards
                ORDER BY Code";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<GiftCard>(sql);
        }

        public async Task<GiftCard> CreateAsync(GiftCard giftCard)
        {
            const string sql = @"
                INSERT INTO Payments.GiftCards (GiftCardId, Code, Balance, CurrencyCode, IsActive)
                OUTPUT INSERTED.GiftCardId, INSERTED.Code, INSERTED.Balance, INSERTED.CurrencyCode, INSERTED.IsActive
                VALUES (@GiftCardId, @Code, @Balance, @CurrencyCode, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<GiftCard>(sql, giftCard);
        }

        public async Task<GiftCard?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT GiftCardId, Code, Balance, CurrencyCode, IsActive
                FROM Payments.GiftCards
                WHERE GiftCardId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<GiftCard>(sql, new { id });
        }

        public async Task<GiftCard?> UpdateAsync(GiftCard giftCard)
        {
            const string sql = @"
                UPDATE Payments.GiftCards
                SET Code = @Code,
                    Balance = @Balance,
                    CurrencyCode = @CurrencyCode,
                    IsActive = @IsActive
                OUTPUT INSERTED.GiftCardId, INSERTED.Code, INSERTED.Balance, INSERTED.CurrencyCode, INSERTED.IsActive
                WHERE GiftCardId = @GiftCardId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<GiftCard>(sql, giftCard);
        }
    }
}
