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
    public class StockItemsRepository : IStockItemsRepository
    {
        private readonly string _cs;
        public StockItemsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<StockItem>> GetAsync()
        {
            const string sql = @"
                SELECT si.WarehouseId,
                       w.Name AS WarehouseName,
                       si.ProductVariantId,
                       v.Sku AS VariantSku,
                       p.Name AS ProductName,
                       si.OnHandQuantity,
                       si.ReservedQuantity,
                       si.SafetyStockQuantity,
                       si.IsActive
                FROM Inventory.StockItems si
                INNER JOIN Inventory.Warehouses w ON w.WarehouseId = si.WarehouseId
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = si.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                ORDER BY w.Name, v.Sku";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<StockItem>(sql);
        }

        public async Task<StockItem?> GetByIdAsync(Guid warehouseId, Guid productVariantId)
        {
            const string sql = "SELECT * FROM Inventory.StockItems WHERE WarehouseId = @warehouseId AND ProductVariantId = @productVariantId";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<StockItem>(sql, new { warehouseId, productVariantId });
        }

        public async Task<StockItem> CreateAsync(StockItem stockItem)
        {
            const string sql = @"
                INSERT INTO Inventory.StockItems (WarehouseId, ProductVariantId, OnHandQuantity, ReservedQuantity, SafetyStockQuantity, IsActive)
                OUTPUT INSERTED.*
                VALUES (@WarehouseId, @ProductVariantId, @OnHandQuantity, @ReservedQuantity, @SafetyStockQuantity, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<StockItem>(sql, stockItem);
        }

        public async Task<StockItem?> UpdateAsync(StockItem stockItem)
        {
            const string sql = @"
                UPDATE Inventory.StockItems
                SET OnHandQuantity = @OnHandQuantity,
                    ReservedQuantity = @ReservedQuantity,
                    SafetyStockQuantity = @SafetyStockQuantity,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE WarehouseId = @WarehouseId AND ProductVariantId = @ProductVariantId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<StockItem>(sql, stockItem);
        }
    }
}
