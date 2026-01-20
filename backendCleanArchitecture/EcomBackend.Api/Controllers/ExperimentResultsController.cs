using AutoMapper;
using EcomBackend.Application.DTOs.Analytics;
using EcomBackend.Application.Interfaces.Analytics;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/experiment-results")]
    public class ExperimentResultsController : ControllerBase
    {
        private readonly IExperimentResultsRepository _repo;
        private readonly IMapper _mapper;

        public ExperimentResultsController(IExperimentResultsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ExperimentResultDto>>(items);

            var columns = new[]
            {
                new { key = "experimentId", label = "ExperimentId" },
                new { key = "experimentName", label = "ExperimentName" },
                new { key = "experimentVariantId", label = "ExperimentVariantId" },
                new { key = "variantName", label = "VariantName" },
                new { key = "exposureCount", label = "ExposureCount" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
