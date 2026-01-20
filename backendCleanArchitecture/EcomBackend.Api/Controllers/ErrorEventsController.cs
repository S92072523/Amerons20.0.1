using AutoMapper;
using EcomBackend.Application.DTOs.Analytics;
using EcomBackend.Application.Interfaces.Analytics;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/error-events")]
    public class ErrorEventsController : ControllerBase
    {
        private readonly IErrorEventsRepository _repo;
        private readonly IMapper _mapper;

        public ErrorEventsController(IErrorEventsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ErrorEventDto>>(items);

            var columns = new[]
            {
                new { key = "errorEventId", label = "ErrorEventId" },
                new { key = "sessionId", label = "SessionId" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "severity", label = "Severity" },
                new { key = "source", label = "Source" },
                new { key = "errorCode", label = "ErrorCode" },
                new { key = "message", label = "Message" },
                new { key = "url", label = "Url" },
                new { key = "userAgent", label = "UserAgent" },
                new { key = "occurredAt", label = "OccurredAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
