using Dapper;
using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Domain.Entities.Analytics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Analytics
{
    public class SessionEventsRepository : ISessionEventsRepository
    {
        private readonly string _cs;
        public SessionEventsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<SessionEvent>> GetAsync()
        {
            const string sql = @"
                SELECT SessionId,
                       CustomerId,
                       FirstSeenAt,
                       LastSeenAt,
                       IsNewVisitor,
                       DeviceType,
                       CountryCode,
                       Region,
                       City,
                       LandingPageUrl,
                       LandingPageType,
                       UtmSource,
                       UtmMedium,
                       UtmCampaign,
                       UtmContent,
                       UtmTerm
                FROM Analytics.Sessions
                ORDER BY FirstSeenAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<SessionEvent>(sql);
        }
    }
}
