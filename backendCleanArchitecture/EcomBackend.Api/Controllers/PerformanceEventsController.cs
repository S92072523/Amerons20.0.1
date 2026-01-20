using AutoMapper;
using EcomBackend.Application.DTOs.Analytics;
using EcomBackend.Application.Interfaces.Analytics;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/performance-events")]
    public class PerformanceEventsController : ControllerBase
    {
        private readonly IPerformanceEventsRepository _repo;
        private readonly IMapper _mapper;

        public PerformanceEventsController(IPerformanceEventsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<PerformanceEventDto>>(items);

            var columns = new[]
            {
                new { key = "performanceEventId", label = "PerformanceEventId" },
                new { key = "sessionId", label = "SessionId" },
                new { key = "pageType", label = "PageType" },
                new { key = "url", label = "Url" },
                new { key = "loadTimeMs", label = "LoadTimeMs" },
                new { key = "firstContentfulPaintMs", label = "FirstContentfulPaintMs" },
                new { key = "largestContentfulPaintMs", label = "LargestContentfulPaintMs" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
