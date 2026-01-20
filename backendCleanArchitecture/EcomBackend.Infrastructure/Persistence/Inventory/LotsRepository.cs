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
    public class LotsRepository : ILotsRepository
    {
        private readonly string _cs;
        public LotsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Lot>> GetAsync()
        {
            const string sql = @"
                SELECT l.LotId,
                       l.ProductVariantId,
                       pv.Sku AS VariantSku,
                       p.Name AS ProductName,
                       l.LotNumber,
                       l.ManufactureDate,
                       l.ExpirationDate,
                       l.Notes,
                       l.IsActive
                FROM Inventory.Lots l
                LEFT JOIN Catalog.ProductVariants pv ON pv.ProductVariantId = l.ProductVariantId
                LEFT JOIN Catalog.Products p ON p.ProductId = pv.ProductId
                ORDER BY l.LotNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Lot>(sql);
        }

        public async Task<Lot?> GetByIdAsync(Guid id)
        {
            const string sql = "SELECT * FROM Inventory.Lots WHERE LotId = @id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Lot>(sql, new { id });
        }

        public async Task<Lot> CreateAsync(Lot lot)
        {
            const string sql = @"
                INSERT INTO Inventory.Lots (LotId, ProductVariantId, LotNumber, ManufactureDate, ExpirationDate, Notes, IsActive)
                OUTPUT INSERTED.*
                VALUES (@LotId, @ProductVariantId, @LotNumber, @ManufactureDate, @ExpirationDate, @Notes, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Lot>(sql, lot);
        }

        public async Task<Lot?> UpdateAsync(Lot lot)
        {
            const string sql = @"
                UPDATE Inventory.Lots
                SET ProductVariantId = @ProductVariantId,
                    LotNumber = @LotNumber,
                    ManufactureDate = @ManufactureDate,
                    ExpirationDate = @ExpirationDate,
                    Notes = @Notes,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE LotId = @LotId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Lot>(sql, lot);
        }
    }
}
