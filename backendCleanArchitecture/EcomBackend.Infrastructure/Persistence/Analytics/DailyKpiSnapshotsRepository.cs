using Dapper;
using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Domain.Entities.Analytics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Analytics
{
    public class DailyKpiSnapshotsRepository : IDailyKpiSnapshotsRepository
    {
        private readonly string _cs;
        public DailyKpiSnapshotsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<DailyKpiSnapshot>> GetAsync()
        {
            const string sql = @"
                SELECT CONCAT(CONVERT(varchar(10), SnapshotDate, 23), '-', COALESCE(Channel,'ALL'), '-', COALESCE(CountryCode,'ALL')) AS DailyKpiSnapshotId,
                       SnapshotDate,
                       Channel,
                       CountryCode,
                       SessionsCount,
                       VisitorsCount,
                       OrdersCount,
                       RevenueAmount,
                       CurrencyCode,
                       NewCustomersCount,
                       IsActive
                FROM Analytics.DailyKpiSnapshots
                ORDER BY SnapshotDate DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<DailyKpiSnapshot>(sql);
        }
    }
}
