using Dapper;
using EcomBackend.Application.Interfaces.Operations;
using EcomBackend.Domain.Entities.Operations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Operations
{
    public class OutboxEventsRepository : IOutboxEventsRepository
    {
        private readonly string _cs;
        public OutboxEventsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<OutboxEvent>> GetAsync()
        {
            const string sql = @"
                SELECT OutboxEventId,
                       AggregateType,
                       AggregateId,
                       EventType,
                       PayloadJson,
                       OccurredAt,
                       ProcessedAt,
                       IsActive
                FROM Operations.OutboxEvents
                ORDER BY ProcessedAt ASC, OccurredAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<OutboxEvent>(sql);
        }
    }
}
