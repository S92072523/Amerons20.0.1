using Dapper;
using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Domain.Entities.Analytics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Analytics
{
    public class ErrorEventsRepository : IErrorEventsRepository
    {
        private readonly string _cs;
        public ErrorEventsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ErrorEvent>> GetAsync()
        {
            const string sql = @"
                SELECT ErrorEventId,
                       SessionId,
                       CustomerId,
                       Severity,
                       Source,
                       ErrorCode,
                       Message,
                       Url,
                       UserAgent,
                       OccurredAt,
                       IsActive
                FROM Analytics.ErrorEvents
                ORDER BY OccurredAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ErrorEvent>(sql);
        }
    }
}
