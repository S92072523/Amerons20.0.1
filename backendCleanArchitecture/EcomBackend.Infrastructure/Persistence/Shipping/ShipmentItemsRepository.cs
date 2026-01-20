using Dapper;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Shipping
{
    public class ShipmentItemsRepository : IShipmentItemsRepository
    {
        private readonly string _cs;
        public ShipmentItemsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ShipmentItem>> GetAsync()
        {
            const string sql = @"
                SELECT si.ShipmentId,
                       CONCAT(CONVERT(varchar(36), si.ShipmentId), '-', CONVERT(varchar(36), si.OrderId), '-', si.OrderLineNumber) AS ShipmentItemId,
                       s.TrackingNumber AS ShipmentNumber,
                       si.OrderId,
                       o.OrderNumber,
                       si.OrderLineNumber,
                       oi.ProductVariantId,
                       v.Sku AS VariantSku,
                       p.Name AS ProductName,
                       si.Quantity,
                       si.IsActive
                FROM Shipping.ShipmentItems si
                INNER JOIN Shipping.Shipments s ON s.ShipmentId = si.ShipmentId
                INNER JOIN Sales.Orders o ON o.OrderId = si.OrderId
                INNER JOIN Sales.OrderItems oi ON oi.OrderId = si.OrderId AND oi.LineNumber = si.OrderLineNumber
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = oi.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                ORDER BY s.TrackingNumber, si.OrderLineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ShipmentItem>(sql);
        }

        public async Task<ShipmentItem> CreateAsync(ShipmentItem entity)
        {
            const string sql = @"
                INSERT INTO Shipping.ShipmentItems (ShipmentId, OrderId, OrderLineNumber, Quantity, IsActive)
                VALUES (@ShipmentId, @OrderId, @OrderLineNumber, @Quantity, @IsActive)";

            using var conn = new SqlConnection(_cs);
            await conn.ExecuteAsync(sql, entity);
            return entity;
        }

        public async Task<ShipmentItem?> GetByIdAsync(Guid shipmentId, Guid orderId, int orderLineNumber)
        {
            const string sql = @"
                SELECT ShipmentId, OrderId, OrderLineNumber, Quantity, IsActive
                FROM Shipping.ShipmentItems
                WHERE ShipmentId = @shipmentId AND OrderId = @orderId AND OrderLineNumber = @orderLineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShipmentItem>(sql, new { shipmentId, orderId, orderLineNumber });
        }

        public async Task<ShipmentItem?> UpdateAsync(ShipmentItem entity)
        {
            const string sql = @"
                UPDATE Shipping.ShipmentItems
                SET Quantity = @Quantity,
                    IsActive = @IsActive
                OUTPUT INSERTED.ShipmentId, INSERTED.OrderId, INSERTED.OrderLineNumber, INSERTED.Quantity, INSERTED.IsActive
                WHERE ShipmentId = @ShipmentId AND OrderId = @OrderId AND OrderLineNumber = @OrderLineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShipmentItem>(sql, entity);
        }
    }
}
