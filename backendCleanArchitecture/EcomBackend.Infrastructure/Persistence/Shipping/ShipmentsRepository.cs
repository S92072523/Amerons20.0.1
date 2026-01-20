using Dapper;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Shipping
{
    public class ShipmentsRepository : IShipmentsRepository
    {
        private readonly string _cs;
        public ShipmentsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Shipment>> GetAsync()
        {
            const string sql = @"
                SELECT s.ShipmentId,
                       s.OrderId,
                       o.OrderNumber,
              s.IsActive,
                       s.WarehouseId,
                       w.Name AS WarehouseName,
                       s.ShippingCarrierId,
                       sc.Name AS ShippingCarrierName,
                       s.ServiceLevel,
                       s.TrackingNumber,
                       s.Status,
                       s.CreatedAt,
                       s.DeliveredAt,
                       s.Incoterm,
                       s.DeclaredValue,
                       s.DeclaredCurrencyCode,
                       s.TransportMode,
                       s.PortOfLoadingCode,
                       s.PortOfLoadingName,
                       s.PortOfDischargeCode,
                       s.PortOfDischargeName
                FROM Shipping.Shipments s
                INNER JOIN Sales.Orders o ON o.OrderId = s.OrderId
                INNER JOIN Inventory.Warehouses w ON w.WarehouseId = s.WarehouseId
                INNER JOIN Shipping.ShippingCarriers sc ON sc.ShippingCarrierId = s.ShippingCarrierId
                ORDER BY s.CreatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Shipment>(sql);
        }

        public async Task<Shipment> CreateAsync(Shipment shipment)
        {
            const string sql = @"
                INSERT INTO Shipping.Shipments (ShipmentId, OrderId, WarehouseId, ShippingCarrierId, ServiceLevel, TrackingNumber, Status, IsActive, CreatedAt, Incoterm, DeclaredValue, DeclaredCurrencyCode, TransportMode, PortOfLoadingCode, PortOfLoadingName, PortOfDischargeCode, PortOfDischargeName)
                OUTPUT INSERTED.*
                VALUES (@ShipmentId, @OrderId, @WarehouseId, @ShippingCarrierId, @ServiceLevel, @TrackingNumber, @Status, @IsActive, GETUTCDATE(), @Incoterm, @DeclaredValue, @DeclaredCurrencyCode, @TransportMode, @PortOfLoadingCode, @PortOfLoadingName, @PortOfDischargeCode, @PortOfDischargeName)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Shipment>(sql, shipment);
        }

        public async Task<Shipment?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ShipmentId, OrderId, WarehouseId, ShippingCarrierId, ServiceLevel, TrackingNumber, Status, IsActive, CreatedAt, DeliveredAt, Incoterm, DeclaredValue, DeclaredCurrencyCode, TransportMode, PortOfLoadingCode, PortOfLoadingName, PortOfDischargeCode, PortOfDischargeName
                FROM Shipping.Shipments
                WHERE ShipmentId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Shipment>(sql, new { id });
        }

        public async Task<Shipment?> UpdateAsync(Shipment shipment)
        {
            const string sql = @"
                UPDATE Shipping.Shipments
                SET OrderId = @OrderId,
                    WarehouseId = @WarehouseId,
                    ShippingCarrierId = @ShippingCarrierId,
                    ServiceLevel = @ServiceLevel,
                    TrackingNumber = @TrackingNumber,
                    Status = @Status,
                    IsActive = @IsActive,
                    DeliveredAt = @DeliveredAt,
                    Incoterm = @Incoterm,
                    DeclaredValue = @DeclaredValue,
                    DeclaredCurrencyCode = @DeclaredCurrencyCode,
                    TransportMode = @TransportMode,
                    PortOfLoadingCode = @PortOfLoadingCode,
                    PortOfLoadingName = @PortOfLoadingName,
                    PortOfDischargeCode = @PortOfDischargeCode,
                    PortOfDischargeName = @PortOfDischargeName
                OUTPUT INSERTED.*
                WHERE ShipmentId = @ShipmentId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Shipment>(sql, shipment);
        }
    }
}
