using Dapper;
using EcomBackend.Application.Interfaces.Analytics;
using EcomBackend.Domain.Entities.Analytics;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Analytics
{
    public class RecommendationAnalyticsRepository : IRecommendationAnalyticsRepository
    {
        private readonly string _cs;
        public RecommendationAnalyticsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<RecommendationAnalyticsEvent>> GetAsync()
        {
            const string sql = @"
                SELECT ri.RecommendationImpressionId AS RecommendationEventId,
                       ri.SessionId,
                       ri.CustomerId,
                       ri.AlgorithmCode,
                       ri.ContextType,
                       ri.ContextId,
                       ri.ProductId,
                       ri.Position,
                       'IMPRESSION' AS EventType,
                       ri.ShownAt AS CreatedAt,
                       ri.IsActive
                FROM Analytics.RecommendationImpressions ri
                UNION ALL
                SELECT rc.RecommendationClickId,
                       ri.SessionId,
                       ri.CustomerId,
                       ri.AlgorithmCode,
                       ri.ContextType,
                       ri.ContextId,
                       ri.ProductId,
                       ri.Position,
                       'CLICK' AS EventType,
                       rc.ClickedAt AS CreatedAt,
                       rc.IsActive
                FROM Analytics.RecommendationClicks rc
                INNER JOIN Analytics.RecommendationImpressions ri
                  ON ri.RecommendationImpressionId = rc.RecommendationImpressionId
                ORDER BY CreatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<RecommendationAnalyticsEvent>(sql);
        }
    }
}
