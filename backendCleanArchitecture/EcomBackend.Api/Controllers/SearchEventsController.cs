using AutoMapper;
using EcomBackend.Application.DTOs.Analytics;
using EcomBackend.Application.Interfaces.Analytics;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/search-events")]
    public class SearchEventsController : ControllerBase
    {
        private readonly ISearchEventsRepository _repo;
        private readonly IMapper _mapper;

        public SearchEventsController(ISearchEventsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<SearchEventDto>>(items);

            var columns = new[]
            {
                new { key = "searchEventId", label = "SearchEventId" },
                new { key = "sessionId", label = "SessionId" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "queryText", label = "QueryText" },
                new { key = "filtersJson", label = "FiltersJson" },
                new { key = "resultsCount", label = "ResultsCount" },
                new { key = "selectedProductId", label = "SelectedProductId" },
                new { key = "createdAt", label = "CreatedAt" },
            };

            return Ok(new { columns, rows });
        }
    }
}
