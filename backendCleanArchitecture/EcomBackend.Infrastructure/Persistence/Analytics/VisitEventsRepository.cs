using Dapper;
using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Domain.Entities.Analytics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Analytics
{
    public class VisitEventsRepository : IVisitEventsRepository
    {
        private readonly string _cs;
        public VisitEventsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<VisitEvent>> GetAsync()
        {
            const string sql = @"
                SELECT VisitEventId,
                       SessionId,
                       CustomerId,
                       EventType,
                       PageType,
                       Url,
                       ReferrerUrl,
                       ProductId,
                       ProductVariantId,
                       OrderId,
                       SearchEventId,
                       UserAgent,
                       IpAddress,
                       CreatedAt,
                       IsActive
                FROM Analytics.VisitEvents
                ORDER BY CreatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<VisitEvent>(sql);
        }
    }
}
