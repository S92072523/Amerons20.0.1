using Dapper;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Shipping
{
    public class ShippingRateQuotesRepository : IShippingRateQuotesRepository
    {
        private readonly string _cs;
        public ShippingRateQuotesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ShippingRateQuote>> GetAsync()
        {
            const string sql = @"
                SELECT srq.ShippingRateQuoteId,
                       srq.OrderId,
                       o.OrderNumber,
                       srq.ShippingCarrierId,
                       sc.Name AS CarrierName,
                       srq.ServiceLevel,
                       srq.Amount,
                       srq.CurrencyCode,
                       srq.ExpiresAt,
                       srq.IsActive
                FROM Shipping.ShippingRateQuotes srq
                INNER JOIN Sales.Orders o ON o.OrderId = srq.OrderId
                INNER JOIN Shipping.ShippingCarriers sc ON sc.ShippingCarrierId = srq.ShippingCarrierId
                ORDER BY srq.ExpiresAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ShippingRateQuote>(sql);
        }

        public async Task<ShippingRateQuote> CreateAsync(ShippingRateQuote entity)
        {
            const string sql = @"
                INSERT INTO Shipping.ShippingRateQuotes (ShippingRateQuoteId, OrderId, ShippingCarrierId, ServiceLevel, Amount, CurrencyCode, ExpiresAt, IsActive)
                VALUES (@ShippingRateQuoteId, @OrderId, @ShippingCarrierId, @ServiceLevel, @Amount, @CurrencyCode, @ExpiresAt, @IsActive)";

            using var conn = new SqlConnection(_cs);
            await conn.ExecuteAsync(sql, entity);
            return entity;
        }

        public async Task<ShippingRateQuote?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ShippingRateQuoteId, OrderId, ShippingCarrierId, ServiceLevel, Amount, CurrencyCode, ExpiresAt, IsActive
                FROM Shipping.ShippingRateQuotes
                WHERE ShippingRateQuoteId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShippingRateQuote>(sql, new { id });
        }

        public async Task<ShippingRateQuote?> UpdateAsync(ShippingRateQuote entity)
        {
            const string sql = @"
                UPDATE Shipping.ShippingRateQuotes
                SET OrderId = @OrderId,
                    ShippingCarrierId = @ShippingCarrierId,
                    ServiceLevel = @ServiceLevel,
                    Amount = @Amount,
                    CurrencyCode = @CurrencyCode,
                    ExpiresAt = @ExpiresAt,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ShippingRateQuoteId = @ShippingRateQuoteId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShippingRateQuote>(sql, entity);
        }
    }
}
