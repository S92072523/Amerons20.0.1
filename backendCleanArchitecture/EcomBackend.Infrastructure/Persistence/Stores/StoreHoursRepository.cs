using Dapper;
using EcomBackend.Application.Interfaces.Stores;
using EcomBackend.Domain.Entities.Stores;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Stores
{
    public class StoreHoursRepository : IStoreHoursRepository
    {
        private readonly string _cs;
        public StoreHoursRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<StoreHour>> GetAsync()
        {
            const string sql = @"
                SELECT sh.StoreLocationId,
                       sl.Code AS StoreCode,
                       sl.Name AS StoreName,
                       sh.DayOfWeek,
                       sh.OpenTime,
                       sh.CloseTime,
                       sh.IsActive
                FROM Stores.StoreHours sh
                INNER JOIN Stores.StoreLocations sl ON sl.StoreLocationId = sh.StoreLocationId
                ORDER BY sl.Code, sh.DayOfWeek";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<StoreHour>(sql);
        }

        public async Task<StoreHour> CreateAsync(StoreHour storeHour)
        {
            const string sql = @"
                INSERT INTO Stores.StoreHours (StoreLocationId, DayOfWeek, OpenTime, CloseTime, IsActive)
                VALUES (@StoreLocationId, @DayOfWeek, @OpenTime, @CloseTime, @IsActive);
                SELECT @StoreLocationId AS StoreLocationId, @DayOfWeek AS DayOfWeek,
                       @OpenTime AS OpenTime, @CloseTime AS CloseTime, @IsActive AS IsActive";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<StoreHour>(sql, storeHour);
        }

        public async Task<StoreHour?> GetByIdAsync(Guid storeLocationId, int dayOfWeek)
        {
            const string sql = @"
                SELECT StoreLocationId, DayOfWeek, OpenTime, CloseTime, IsActive
                FROM Stores.StoreHours
                WHERE StoreLocationId = @storeLocationId AND DayOfWeek = @dayOfWeek";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<StoreHour>(sql, new { storeLocationId, dayOfWeek });
        }

        public async Task<StoreHour?> UpdateAsync(StoreHour storeHour)
        {
            const string sql = @"
                UPDATE Stores.StoreHours
                SET OpenTime = @OpenTime,
                    CloseTime = @CloseTime,
                    IsActive = @IsActive
                OUTPUT INSERTED.StoreLocationId, INSERTED.DayOfWeek, INSERTED.OpenTime, INSERTED.CloseTime, INSERTED.IsActive
                WHERE StoreLocationId = @StoreLocationId AND DayOfWeek = @DayOfWeek";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<StoreHour>(sql, storeHour);
        }
    }
}
