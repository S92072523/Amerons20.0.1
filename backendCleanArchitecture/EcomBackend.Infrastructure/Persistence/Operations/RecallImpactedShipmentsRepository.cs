using Dapper;
using EcomBackend.Application.Interfaces.Operations;
using EcomBackend.Domain.Entities.Operations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Operations
{
    public class RecallImpactedShipmentsRepository : IRecallImpactedShipmentsRepository
    {
        private readonly string _cs;
        public RecallImpactedShipmentsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<RecallImpactedShipment>> GetAsync()
        {
            const string sql = @"
                SELECT pr.ProductRecallId,
                       pr.RecallCode,
                       sil.ShipmentId,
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
                FROM Operations.ProductRecalls pr
                INNER JOIN Shipping.ShipmentItemLots sil ON 1=1
                INNER JOIN Shipping.Shipments s ON s.ShipmentId = sil.ShipmentId
                INNER JOIN Inventory.Lots l ON l.LotId = sil.LotId
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = l.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                WHERE (pr.LotId IS NOT NULL AND sil.LotId = pr.LotId)
                   OR (pr.LotId IS NULL AND pr.ProductVariantId IS NOT NULL AND l.ProductVariantId = pr.ProductVariantId)
                ORDER BY pr.RecallCode, s.TrackingNumber, l.LotNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<RecallImpactedShipment>(sql);
        }
    }
}
