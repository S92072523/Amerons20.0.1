using AutoMapper;
using EcomBackend.Application.DTOs.Analytics;
using EcomBackend.Application.Interfaces.Analytics;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/daily-kpi-snapshots")]
    public class DailyKpiSnapshotsController : ControllerBase
    {
        private readonly IDailyKpiSnapshotsRepository _repo;
        private readonly IMapper _mapper;

        public DailyKpiSnapshotsController(IDailyKpiSnapshotsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<DailyKpiSnapshotDto>>(items);

            var columns = new[]
            {
                new { key = "dailyKpiSnapshotId", label = "DailyKpiSnapshotId" },
                new { key = "snapshotDate", label = "SnapshotDate" },
                new { key = "channel", label = "Channel" },
                new { key = "countryCode", label = "CountryCode" },
                new { key = "sessionsCount", label = "SessionsCount" },
                new { key = "visitorsCount", label = "VisitorsCount" },
                new { key = "ordersCount", label = "OrdersCount" },
                new { key = "revenueAmount", label = "RevenueAmount" },
                new { key = "currencyCode", label = "CurrencyCode" },
                new { key = "newCustomersCount", label = "NewCustomersCount" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
