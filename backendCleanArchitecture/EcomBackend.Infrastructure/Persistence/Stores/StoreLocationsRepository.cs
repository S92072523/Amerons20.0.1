using Dapper;
using EcomBackend.Application.Interfaces.Stores;
using EcomBackend.Domain.Entities.Stores;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Stores
{
    public class StoreLocationsRepository : IStoreLocationsRepository
    {
        private readonly string _cs;
        public StoreLocationsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<StoreLocation>> GetAsync()
        {
            const string sql = @"
                SELECT sl.StoreLocationId,
                       sl.Code,
                       sl.Name,
                       sl.WarehouseId,
                       w.Code AS WarehouseCode,
                       w.Name AS WarehouseName,
                       sl.AddressId,
                       addr.Line1 AS AddressLine1,
                       addr.Line2 AS AddressLine2,
                       addr.City,
                       addr.Region,
                       addr.PostalCode,
                       addr.CountryCode,
                       sl.PhoneE164,
                       sl.IsActive
                FROM Stores.StoreLocations sl
                INNER JOIN Inventory.Warehouses w ON w.WarehouseId = sl.WarehouseId
                LEFT JOIN Customers.CustomerAddresses addr ON addr.AddressId = sl.AddressId
                ORDER BY sl.Code";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<StoreLocation>(sql);
        }

        public async Task<StoreLocation> CreateAsync(StoreLocation location)
        {
            const string sql = @"
                INSERT INTO Stores.StoreLocations (StoreLocationId, Code, Name, WarehouseId, AddressId, PhoneE164, IsActive)
                OUTPUT INSERTED.*
                VALUES (@StoreLocationId, @Code, @Name, @WarehouseId, @AddressId, @PhoneE164, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<StoreLocation>(sql, location);
        }

        public async Task<StoreLocation?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT StoreLocationId, Code, Name, WarehouseId, AddressId, PhoneE164, IsActive
                FROM Stores.StoreLocations
                WHERE StoreLocationId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<StoreLocation>(sql, new { id });
        }

        public async Task<StoreLocation?> UpdateAsync(StoreLocation location)
        {
            const string sql = @"
                UPDATE Stores.StoreLocations
                SET Code = @Code,
                    Name = @Name,
                    WarehouseId = @WarehouseId,
                    AddressId = @AddressId,
                    PhoneE164 = @PhoneE164,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE StoreLocationId = @StoreLocationId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<StoreLocation>(sql, location);
        }
    }
}
