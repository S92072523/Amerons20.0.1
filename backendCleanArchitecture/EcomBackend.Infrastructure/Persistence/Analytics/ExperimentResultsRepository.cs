using Dapper;
using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Domain.Entities.Analytics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Analytics
{
    public class ExperimentResultsRepository : IExperimentResultsRepository
    {
        private readonly string _cs;
        public ExperimentResultsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ExperimentResult>> GetAsync()
        {
            const string sql = @"
                SELECT ev.ExperimentId,
                       e.Code + ' - ' + e.Name AS ExperimentName,
                       ev.ExperimentVariantId,
                       ev.Code + ' - ' + ev.Name AS VariantName,
                       COUNT(ex.ExperimentExposureId) AS ExposureCount,
                       ev.IsActive
                FROM Analytics.ExperimentVariants ev
                INNER JOIN Analytics.Experiments e ON e.ExperimentId = ev.ExperimentId
                LEFT JOIN Analytics.ExperimentExposures ex ON ex.ExperimentVariantId = ev.ExperimentVariantId
                GROUP BY ev.ExperimentId, e.Code, e.Name, ev.ExperimentVariantId, ev.Code, ev.Name, ev.IsActive
                ORDER BY e.Name, ev.Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ExperimentResult>(sql);
        }
    }
}
