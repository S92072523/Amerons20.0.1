using Dapper;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Shipping
{
    public class ShippingRateQuoteChargesRepository : IShippingRateQuoteChargesRepository
    {
        private readonly string _cs;
        public ShippingRateQuoteChargesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ShippingRateQuoteCharge>> GetAsync()
        {
            const string sql = @"
                SELECT src.ShippingRateQuoteChargeId,
                       src.ShippingRateQuoteId,
                       src.ShippingChargeTypeId,
                       sct.Code AS ChargeTypeCode,
                       sct.Name AS ChargeTypeName,
                       src.Amount,
                       src.CurrencyCode,
                       src.Description,
                       src.IsActive
                FROM Shipping.ShippingRateQuoteCharges src
                INNER JOIN Shipping.ShippingChargeTypes sct ON sct.ShippingChargeTypeId = src.ShippingChargeTypeId
                ORDER BY src.ShippingRateQuoteId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ShippingRateQuoteCharge>(sql);
        }

        public async Task<ShippingRateQuoteCharge> CreateAsync(ShippingRateQuoteCharge charge)
        {
            const string sql = @"
                INSERT INTO Shipping.ShippingRateQuoteCharges (ShippingRateQuoteChargeId, ShippingRateQuoteId, ShippingChargeTypeId, Amount, CurrencyCode, Description, IsActive)
                OUTPUT INSERTED.*
                VALUES (@ShippingRateQuoteChargeId, @ShippingRateQuoteId, @ShippingChargeTypeId, @Amount, @CurrencyCode, @Description, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ShippingRateQuoteCharge>(sql, charge);
        }

        public async Task<ShippingRateQuoteCharge?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ShippingRateQuoteChargeId, ShippingRateQuoteId, ShippingChargeTypeId, Amount, CurrencyCode, Description, IsActive
                FROM Shipping.ShippingRateQuoteCharges
                WHERE ShippingRateQuoteChargeId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShippingRateQuoteCharge>(sql, new { id });
        }

        public async Task<ShippingRateQuoteCharge?> UpdateAsync(ShippingRateQuoteCharge charge)
        {
            const string sql = @"
                UPDATE Shipping.ShippingRateQuoteCharges
                SET ShippingRateQuoteId = @ShippingRateQuoteId,
                    ShippingChargeTypeId = @ShippingChargeTypeId,
                    Amount = @Amount,
                    CurrencyCode = @CurrencyCode,
                    Description = @Description,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ShippingRateQuoteChargeId = @ShippingRateQuoteChargeId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShippingRateQuoteCharge>(sql, charge);
        }
    }
}
