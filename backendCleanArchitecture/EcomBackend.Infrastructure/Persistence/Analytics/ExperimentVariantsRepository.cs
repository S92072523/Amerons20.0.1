using Dapper;
using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Domain.Entities.Analytics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Analytics
{
    public class ExperimentVariantsRepository : IExperimentVariantsRepository
    {
        private readonly string _cs;
        public ExperimentVariantsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ExperimentVariant>> GetAsync()
        {
            const string sql = @"
                SELECT ExperimentVariantId,
                       ExperimentId,
                       Code,
                       Name,
                       AllocationPercent,
                       IsActive
                FROM Analytics.ExperimentVariants
                ORDER BY Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ExperimentVariant>(sql);
        }
    }
}
