using Dapper;
using EcomBackend.Application.Interfaces.Inventory;
using EcomBackend.Domain.Entities.Inventory;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Inventory
{
    public class LotStockItemsRepository : ILotStockItemsRepository
    {
        private readonly string _cs;
        public LotStockItemsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<LotStockItem>> GetAsync()
        {
            const string sql = @"
                SELECT lsi.WarehouseId,
                       w.Name AS WarehouseName,
                       lsi.LotId,
                       l.LotNumber,
                       l.ProductVariantId,
                       v.Sku AS VariantSku,
                       p.Name AS ProductName,
                       lsi.OnHandQuantity,
                       lsi.ReservedQuantity,
                       lsi.IsActive
                FROM Inventory.LotStockItems lsi
                INNER JOIN Inventory.Warehouses w ON w.WarehouseId = lsi.WarehouseId
                INNER JOIN Inventory.Lots l ON l.LotId = lsi.LotId
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = l.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                ORDER BY w.Name, l.LotNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<LotStockItem>(sql);
        }

        public async Task<LotStockItem?> GetByIdAsync(Guid warehouseId, Guid lotId)
        {
            const string sql = "SELECT * FROM Inventory.LotStockItems WHERE WarehouseId = @warehouseId AND LotId = @lotId";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<LotStockItem>(sql, new { warehouseId, lotId });
        }

        public async Task<LotStockItem> CreateAsync(LotStockItem lotStockItem)
        {
            const string sql = @"
                INSERT INTO Inventory.LotStockItems (
                    WarehouseId,
                    LotId,
                    OnHandQuantity,
                    ReservedQuantity,
                    IsActive)
                VALUES (
                    @WarehouseId,
                    @LotId,
                    @OnHandQuantity,
                    @ReservedQuantity,
                    @IsActive);

                SELECT lsi.WarehouseId,
                       w.Name AS WarehouseName,
                       lsi.LotId,
                       l.LotNumber,
                       l.ProductVariantId,
                       v.Sku AS VariantSku,
                       p.Name AS ProductName,
                       lsi.OnHandQuantity,
                       lsi.ReservedQuantity,
                       lsi.IsActive
                FROM Inventory.LotStockItems lsi
                INNER JOIN Inventory.Warehouses w ON w.WarehouseId = lsi.WarehouseId
                INNER JOIN Inventory.Lots l ON l.LotId = lsi.LotId
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = l.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                WHERE lsi.WarehouseId = @WarehouseId AND lsi.LotId = @LotId";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<LotStockItem>(sql, lotStockItem);
        }

        public async Task<LotStockItem?> UpdateAsync(LotStockItem lotStockItem)
        {
            const string sql = @"
                UPDATE Inventory.LotStockItems
                SET OnHandQuantity = @OnHandQuantity,
                    ReservedQuantity = @ReservedQuantity,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE WarehouseId = @WarehouseId AND LotId = @LotId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<LotStockItem>(sql, lotStockItem);
        }
    }
}
