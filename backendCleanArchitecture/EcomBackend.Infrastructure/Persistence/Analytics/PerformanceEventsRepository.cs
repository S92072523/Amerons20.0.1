using Dapper;
using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Domain.Entities.Analytics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Analytics
{
    public class PerformanceEventsRepository : IPerformanceEventsRepository
    {
        private readonly string _cs;
        public PerformanceEventsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<PerformanceEvent>> GetAsync()
        {
            const string sql = @"
                SELECT PerformanceEventId,
                       SessionId,
                       PageType,
                       Url,
                       LoadTimeMs,
                       FirstContentfulPaintMs,
                       LargestContentfulPaintMs,
                       CreatedAt,
                       IsActive
                FROM Analytics.PerformanceEvents
                ORDER BY CreatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<PerformanceEvent>(sql);
        }
    }
}
