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
    public class WarehousesRepository : IWarehousesRepository
    {
        private readonly string _cs;
        public WarehousesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Warehouse>> GetAsync()
        {
            const string sql = @"
                SELECT WarehouseId,
                       Code,
                       Name,
                       CountryCode,
                       IsStore,
                       IsActive
                FROM Inventory.Warehouses
                ORDER BY Code";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Warehouse>(sql);
        }

        public async Task<Warehouse?> GetByIdAsync(Guid id)
        {
            const string sql = "SELECT * FROM Inventory.Warehouses WHERE WarehouseId = @id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Warehouse>(sql, new { id });
        }

        public async Task<Warehouse> CreateAsync(Warehouse warehouse)
        {
            const string sql = @"
                INSERT INTO Inventory.Warehouses (WarehouseId, Code, Name, CountryCode, IsStore, IsActive)
                OUTPUT INSERTED.WarehouseId, INSERTED.Code, INSERTED.Name, INSERTED.CountryCode, INSERTED.IsStore, INSERTED.IsActive
                VALUES (@WarehouseId, @Code, @Name, @CountryCode, @IsStore, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Warehouse>(sql, warehouse);
        }

        public async Task<Warehouse?> UpdateAsync(Warehouse warehouse)
        {
            const string sql = @"
                UPDATE Inventory.Warehouses
                SET Code = @Code,
                    Name = @Name,
                    CountryCode = @CountryCode,
                    IsStore = @IsStore,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE WarehouseId = @WarehouseId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Warehouse>(sql, warehouse);
        }
    }
}
