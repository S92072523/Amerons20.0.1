using AutoMapper;
using EcomBackend.Application.DTOs.Analytics;
using EcomBackend.Application.Interfaces.Analytics;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/recommendation-analytics")]
    public class RecommendationAnalyticsController : ControllerBase
    {
        private readonly IRecommendationAnalyticsRepository _repo;
        private readonly IMapper _mapper;

        public RecommendationAnalyticsController(IRecommendationAnalyticsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<RecommendationAnalyticsEventDto>>(items);

            var columns = new[]
            {
                new { key = "recommendationEventId", label = "RecommendationEventId" },
                new { key = "sessionId", label = "SessionId" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "algorithmCode", label = "AlgorithmCode" },
                new { key = "contextType", label = "ContextType" },
                new { key = "contextId", label = "ContextId" },
                new { key = "productId", label = "ProductId" },
                new { key = "position", label = "Position" },
                new { key = "eventType", label = "EventType" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
