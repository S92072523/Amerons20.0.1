using AutoMapper;
using EcomBackend.Application.DTOs.Analytics;
using EcomBackend.Application.Interfaces.Analytics;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/experiments")]
    public class ExperimentsController : ControllerBase
    {
        private readonly IExperimentsRepository _repo;
        private readonly IMapper _mapper;

        public ExperimentsController(IExperimentsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ExperimentDto>>(items);

            var columns = new[]
            {
                new { key = "experimentId", label = "ExperimentId" },
                new { key = "code", label = "Code" },
                new { key = "name", label = "Name" },
                new { key = "description", label = "Description" },
                new { key = "status", label = "Status" },
                new { key = "startsAt", label = "StartsAt" },
                new { key = "endsAt", label = "EndsAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
