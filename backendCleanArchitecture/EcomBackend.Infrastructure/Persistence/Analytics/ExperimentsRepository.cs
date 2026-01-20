using Dapper;
using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Domain.Entities.Analytics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Analytics
{
    public class ExperimentsRepository : IExperimentsRepository
    {
        private readonly string _cs;
        public ExperimentsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Experiment>> GetAsync()
        {
            const string sql = @"
                SELECT ExperimentId,
                       Code,
                       Name,
                       Description,
                       Status,
                       StartsAt,
                       EndsAt,
                       IsActive
                FROM Analytics.Experiments
                ORDER BY StartsAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Experiment>(sql);
        }
    }
}
