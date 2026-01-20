using Dapper;
using EcomBackend.Application.Interfaces.Pricing;
using EcomBackend.Domain.Entities.Pricing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Pricing
{
    public class PriceListsRepository : IPriceListsRepository
    {
        private readonly string _cs;
        public PriceListsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<PriceList>> GetAsync()
        {
            const string sql = @"
                SELECT PriceListId,
                       Name,
                       CurrencyCode,
                       CountryCode,
                       Channel,
                       ValidFrom,
                       ValidTo,
                       IsDefault,
                       IsActive
                FROM Pricing.PriceLists
                ORDER BY Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<PriceList>(sql);
        }

    public async Task<PriceList?> GetByIdAsync(global::System.Guid id)
        {
            const string sql = @"
                SELECT PriceListId,
                       Name,
                       CurrencyCode,
                       CountryCode,
                       Channel,
                       ValidFrom,
                       ValidTo,
                       IsDefault,
                       IsActive
                FROM Pricing.PriceLists
                WHERE PriceListId = @Id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<PriceList>(sql, new { Id = id });
        }

        public async Task<PriceList> CreateAsync(PriceList priceList)
        {
            const string sql = @"
                INSERT INTO Pricing.PriceLists (PriceListId, Name, CurrencyCode, CountryCode, Channel, ValidFrom, ValidTo, IsDefault, IsActive)
                OUTPUT INSERTED.PriceListId, INSERTED.Name, INSERTED.CurrencyCode, INSERTED.CountryCode, INSERTED.Channel, INSERTED.ValidFrom, INSERTED.ValidTo, INSERTED.IsDefault, INSERTED.IsActive
                VALUES (@PriceListId, @Name, @CurrencyCode, @CountryCode, @Channel, @ValidFrom, @ValidTo, @IsDefault, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<PriceList>(sql, priceList);
        }

        public async Task<PriceList?> UpdateAsync(PriceList priceList)
        {
            const string sql = @"
                UPDATE Pricing.PriceLists
                SET Name = @Name,
                    CurrencyCode = @CurrencyCode,
                    CountryCode = @CountryCode,
                    Channel = @Channel,
                    ValidFrom = @ValidFrom,
                    ValidTo = @ValidTo,
                    IsDefault = @IsDefault,
                    IsActive = @IsActive
                OUTPUT INSERTED.PriceListId, INSERTED.Name, INSERTED.CurrencyCode, INSERTED.CountryCode, INSERTED.Channel, INSERTED.ValidFrom, INSERTED.ValidTo, INSERTED.IsDefault, INSERTED.IsActive
                WHERE PriceListId = @PriceListId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<PriceList>(sql, priceList);
        }
    }
}
