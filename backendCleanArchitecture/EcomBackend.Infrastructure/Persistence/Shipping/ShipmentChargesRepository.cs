using Dapper;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Shipping
{
    public class ShipmentChargesRepository : IShipmentChargesRepository
    {
        private readonly string _cs;
        public ShipmentChargesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ShipmentCharge>> GetAsync()
        {
            const string sql = @"
                SELECT sc.ShipmentChargeId,
                       sc.ShipmentId,
                       s.TrackingNumber AS ShipmentNumber,
                       sc.ShippingChargeTypeId,
                       sct.Code AS ChargeTypeCode,
                       sct.Name AS ChargeTypeName,
                       sc.Amount,
                       sc.CurrencyCode,
                       sc.Description,
                       sc.IsCustomerCharge,
                       sc.IsActive
                FROM Shipping.ShipmentCharges sc
                INNER JOIN Shipping.Shipments s ON s.ShipmentId = sc.ShipmentId
                INNER JOIN Shipping.ShippingChargeTypes sct ON sct.ShippingChargeTypeId = sc.ShippingChargeTypeId
                ORDER BY sc.ShipmentId, sct.Code";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ShipmentCharge>(sql);
        }

        public async Task<ShipmentCharge> CreateAsync(ShipmentCharge entity)
        {
            const string sql = @"
                INSERT INTO Shipping.ShipmentCharges (ShipmentChargeId, ShipmentId, ShippingChargeTypeId, Amount, CurrencyCode, Description, IsCustomerCharge, IsActive)
                VALUES (@ShipmentChargeId, @ShipmentId, @ShippingChargeTypeId, @Amount, @CurrencyCode, @Description, @IsCustomerCharge, @IsActive)";

            using var conn = new SqlConnection(_cs);
            await conn.ExecuteAsync(sql, entity);
            return entity;
        }

        public async Task<ShipmentCharge?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ShipmentChargeId, ShipmentId, ShippingChargeTypeId, Amount, CurrencyCode, Description, IsCustomerCharge, IsActive
                FROM Shipping.ShipmentCharges
                WHERE ShipmentChargeId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShipmentCharge>(sql, new { id });
        }

        public async Task<ShipmentCharge?> UpdateAsync(ShipmentCharge entity)
        {
            const string sql = @"
                UPDATE Shipping.ShipmentCharges
                SET ShipmentId = @ShipmentId,
                    ShippingChargeTypeId = @ShippingChargeTypeId,
                    Amount = @Amount,
                    CurrencyCode = @CurrencyCode,
                    Description = @Description,
                    IsCustomerCharge = @IsCustomerCharge,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ShipmentChargeId = @ShipmentChargeId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShipmentCharge>(sql, entity);
        }
    }
}
