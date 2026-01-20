using Dapper;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Shipping
{
    public class ShipmentItemLotsRepository : IShipmentItemLotsRepository
    {
        private readonly string _cs;
        public ShipmentItemLotsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ShipmentItemLot>> GetAsync()
        {
            const string sql = @"
                SELECT sil.ShipmentId,
                       CONCAT(CONVERT(varchar(36), sil.ShipmentId), '-', CONVERT(varchar(36), sil.LotId), '-', sil.OrderLineNumber) AS ShipmentItemLotId,
                       s.TrackingNumber AS ShipmentNumber,
                       sil.OrderId,
                       sil.OrderLineNumber,
                       sil.LotId,
                       l.LotNumber,
                       l.ProductVariantId,
                       v.Sku AS VariantSku,
                       p.Name AS ProductName,
                       sil.Quantity,
                       sil.IsActive
                FROM Shipping.ShipmentItemLots sil
                INNER JOIN Shipping.Shipments s ON s.ShipmentId = sil.ShipmentId
                INNER JOIN Inventory.Lots l ON l.LotId = sil.LotId
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = l.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                ORDER BY s.TrackingNumber, l.LotNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ShipmentItemLot>(sql);
        }

        public async Task<ShipmentItemLot> CreateAsync(ShipmentItemLot entity)
        {
            const string sql = @"
                INSERT INTO Shipping.ShipmentItemLots (ShipmentId, OrderId, OrderLineNumber, LotId, Quantity, IsActive)
                VALUES (@ShipmentId, @OrderId, @OrderLineNumber, @LotId, @Quantity, @IsActive)";

            using var conn = new SqlConnection(_cs);
            await conn.ExecuteAsync(sql, entity);
            return entity;
        }

        public async Task<ShipmentItemLot?> GetByIdAsync(Guid shipmentId, Guid orderId, int orderLineNumber, Guid lotId)
        {
            const string sql = @"
                SELECT ShipmentId, OrderId, OrderLineNumber, LotId, Quantity, IsActive
                FROM Shipping.ShipmentItemLots
                WHERE ShipmentId = @shipmentId AND OrderId = @orderId AND OrderLineNumber = @orderLineNumber AND LotId = @lotId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShipmentItemLot>(sql, new { shipmentId, orderId, orderLineNumber, lotId });
        }

        public async Task<ShipmentItemLot?> UpdateAsync(ShipmentItemLot entity)
        {
            const string sql = @"
                UPDATE Shipping.ShipmentItemLots
                SET Quantity = @Quantity,
                    IsActive = @IsActive
                OUTPUT INSERTED.ShipmentId, INSERTED.OrderId, INSERTED.OrderLineNumber, INSERTED.LotId, INSERTED.Quantity, INSERTED.IsActive
                WHERE ShipmentId = @ShipmentId AND OrderId = @OrderId AND OrderLineNumber = @OrderLineNumber AND LotId = @LotId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShipmentItemLot>(sql, entity);
        }
    }
}
