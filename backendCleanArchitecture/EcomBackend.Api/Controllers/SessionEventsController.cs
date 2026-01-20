using AutoMapper;
using EcomBackend.Application.DTOs.Analytics;
using EcomBackend.Application.Interfaces.Analytics;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/sessions")]
    public class SessionEventsController : ControllerBase
    {
        private readonly ISessionEventsRepository _repo;
        private readonly IMapper _mapper;

        public SessionEventsController(ISessionEventsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<SessionEventDto>>(items);

            var columns = new[]
            {
                new { key = "sessionId", label = "SessionId" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "firstSeenAt", label = "FirstSeenAt" },
                new { key = "lastSeenAt", label = "LastSeenAt" },
                new { key = "isNewVisitor", label = "IsNewVisitor" },
                new { key = "deviceType", label = "DeviceType" },
                new { key = "countryCode", label = "CountryCode" },
                new { key = "region", label = "Region" },
                new { key = "city", label = "City" },
                new { key = "landingPageUrl", label = "LandingPageUrl" },
                new { key = "landingPageType", label = "LandingPageType" },
                new { key = "utmSource", label = "UtmSource" },
                new { key = "utmMedium", label = "UtmMedium" },
                new { key = "utmCampaign", label = "UtmCampaign" },
                new { key = "utmContent", label = "UtmContent" },
                new { key = "utmTerm", label = "UtmTerm" },
            };

            return Ok(new { columns, rows });
        }
    }
}
