using EcomBackend.Domain.Entities.Analytics;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Analytics
{
    public interface IRecommendationAnalyticsRepository
    {
        Task<IEnumerable<RecommendationAnalyticsEvent>> GetAsync();
    }
}
