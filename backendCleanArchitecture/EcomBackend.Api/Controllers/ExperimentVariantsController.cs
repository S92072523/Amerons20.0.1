using AutoMapper;
using EcomBackend.Application.DTOs.Analytics;
using EcomBackend.Application.Interfaces.Analytics;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/experiment-variants")]
    public class ExperimentVariantsController : ControllerBase
    {
        private readonly IExperimentVariantsRepository _repo;
        private readonly IMapper _mapper;

        public ExperimentVariantsController(IExperimentVariantsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ExperimentVariantDto>>(items);

            var columns = new[]
            {
                new { key = "experimentVariantId", label = "ExperimentVariantId" },
                new { key = "experimentId", label = "ExperimentId" },
                new { key = "code", label = "Code" },
                new { key = "name", label = "Name" },
                new { key = "allocationPercent", label = "AllocationPercent" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
