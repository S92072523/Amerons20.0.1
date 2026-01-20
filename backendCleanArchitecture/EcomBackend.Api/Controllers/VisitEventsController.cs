using AutoMapper;
using EcomBackend.Application.DTOs.Analytics;
using EcomBackend.Application.Interfaces.Analytics;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/visit-events")]
    public class VisitEventsController : ControllerBase
    {
        private readonly IVisitEventsRepository _repo;
        private readonly IMapper _mapper;

        public VisitEventsController(IVisitEventsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<VisitEventDto>>(items);

            var columns = new[]
            {
                new { key = "visitEventId", label = "VisitEventId" },
                new { key = "sessionId", label = "SessionId" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "eventType", label = "EventType" },
                new { key = "pageType", label = "PageType" },
                new { key = "url", label = "Url" },
                new { key = "referrerUrl", label = "ReferrerUrl" },
                new { key = "productId", label = "ProductId" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "orderId", label = "OrderId" },
                new { key = "searchEventId", label = "SearchEventId" },
                new { key = "userAgent", label = "UserAgent" },
                new { key = "ipAddress", label = "IpAddress" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
