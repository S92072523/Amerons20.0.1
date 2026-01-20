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
    public class InventoryReservationsRepository : IInventoryReservationsRepository
    {
        private readonly string _cs;
        public InventoryReservationsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<InventoryReservation>> GetAsync()
        {
            const string sql = @"
                SELECT ir.InventoryReservationId,
                       ir.WarehouseId,
                       w.Name AS WarehouseName,
                       ir.ProductVariantId,
                       v.Sku AS VariantSku,
                       p.Name AS ProductName,
                       ir.OrderId,
                       ir.Quantity,
                       ir.Purpose,
                       ir.ExpiresAt,
                       ir.IsActive
                FROM Inventory.InventoryReservations ir
                INNER JOIN Inventory.Warehouses w ON w.WarehouseId = ir.WarehouseId
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = ir.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                ORDER BY ir.ExpiresAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<InventoryReservation>(sql);
        }

        public async Task<InventoryReservation?> GetByIdAsync(Guid id)
        {
            const string sql = "SELECT * FROM Inventory.InventoryReservations WHERE InventoryReservationId = @id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<InventoryReservation>(sql, new { id });
        }

        public async Task<InventoryReservation> CreateAsync(InventoryReservation reservation)
        {
            const string sql = @"
                INSERT INTO Inventory.InventoryReservations (
                    InventoryReservationId,
                    WarehouseId,
                    ProductVariantId,
                    OrderId,
                    Quantity,
                    Purpose,
                    ExpiresAt,
                    IsActive)
                VALUES (
                    @InventoryReservationId,
                    @WarehouseId,
                    @ProductVariantId,
                    @OrderId,
                    @Quantity,
                    @Purpose,
                    @ExpiresAt,
                    @IsActive);

                SELECT ir.InventoryReservationId,
                       ir.WarehouseId,
                       w.Name AS WarehouseName,
                       ir.ProductVariantId,
                       v.Sku AS VariantSku,
                       p.Name AS ProductName,
                       ir.OrderId,
                       ir.Quantity,
                       ir.Purpose,
                       ir.ExpiresAt,
                       ir.IsActive
                FROM Inventory.InventoryReservations ir
                INNER JOIN Inventory.Warehouses w ON w.WarehouseId = ir.WarehouseId
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = ir.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                WHERE ir.InventoryReservationId = @InventoryReservationId";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<InventoryReservation>(sql, reservation);
        }

        public async Task<InventoryReservation?> UpdateAsync(InventoryReservation reservation)
        {
            const string sql = @"
                UPDATE Inventory.InventoryReservations
                SET WarehouseId = @WarehouseId,
                    ProductVariantId = @ProductVariantId,
                    OrderId = @OrderId,
                    Quantity = @Quantity,
                    Purpose = @Purpose,
                    ExpiresAt = @ExpiresAt,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE InventoryReservationId = @InventoryReservationId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<InventoryReservation>(sql, reservation);
        }
    }
}
