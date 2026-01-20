using Dapper;
using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Domain.Entities.Analytics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Analytics
{
    public class SearchEventsRepository : ISearchEventsRepository
    {
        private readonly string _cs;
        public SearchEventsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<SearchEvent>> GetAsync()
        {
            const string sql = @"
                SELECT SearchEventId,
                       SessionId,
                       CustomerId,
                       QueryText,
                       FiltersJson,
                       ResultsCount,
                       SelectedProductId,
                       CreatedAt
                FROM Analytics.SearchEvents
                ORDER BY CreatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<SearchEvent>(sql);
        }
    }
}
