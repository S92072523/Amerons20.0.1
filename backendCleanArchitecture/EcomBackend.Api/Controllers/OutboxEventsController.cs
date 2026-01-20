using AutoMapper;
using EcomBackend.Application.DTOs.Operations;
using EcomBackend.Application.Interfaces.Operations;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/outbox-events")]
    public class OutboxEventsController : ControllerBase
    {
        private readonly IOutboxEventsRepository _repo;
        private readonly IMapper _mapper;

        public OutboxEventsController(IOutboxEventsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<OutboxEventDto>>(items);

            var columns = new[]
            {
                new { key = "outboxEventId", label = "OutboxEventId" },
                new { key = "aggregateType", label = "AggregateType" },
                new { key = "aggregateId", label = "AggregateId" },
                new { key = "eventType", label = "EventType" },
                new { key = "payloadJson", label = "PayloadJson" },
                new { key = "occurredAt", label = "OccurredAt" },
                new { key = "processedAt", label = "ProcessedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
