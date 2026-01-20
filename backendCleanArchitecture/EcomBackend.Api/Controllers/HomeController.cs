
using AutoMapper;
using EcomBackend.Application.DTOs.Home;
using EcomBackend.Application.Interfaces.Home;
using Microsoft.AspNetCore.Mvc;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/section-one")]
    public class SectionOneController : ControllerBase
    {
        private readonly ISectionOneRepository _repo;
        private readonly IMapper _mapper;
        public SectionOneController(ISectionOneRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SectionOneDto>>> Get()
        {
            var items = await _repo.GetAsync();
            return Ok(_mapper.Map<IEnumerable<SectionOneDto>>(items));
        }
    }

    [ApiController]
    [Route("api/section-two")]
    public class SectionTwoController : ControllerBase
    {
        private readonly ISectionTwoRepository _repo;
        private readonly IMapper _mapper;
        public SectionTwoController(ISectionTwoRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var cats = await _repo.GetCategoriesAsync();
            return Ok(new { categories = cats, items = _mapper.Map<IEnumerable<SectionTwoDto>>(items) });
        }
    }

    [ApiController]
    [Route("api/section-three")]
    public class SectionThreeController : ControllerBase
    {
        private readonly ISectionThreeRepository _repo;
        private readonly IMapper _mapper;
        public SectionThreeController(ISectionThreeRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SectionThreeDto>>> Get()
        {
            var items = await _repo.GetAsync();
            return Ok(_mapper.Map<IEnumerable<SectionThreeDto>>(items));
        }
    }

    [ApiController]
    [Route("api/section-four")]
    public class SectionFourController : ControllerBase
    {
        private readonly ISectionFourRepository _repo;
        private readonly IMapper _mapper;
        public SectionFourController(ISectionFourRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SectionFourDto>>> Get()
        {
            var items = await _repo.GetAsync();
            return Ok(_mapper.Map<IEnumerable<SectionFourDto>>(items));
        }
    }

    [ApiController]
    [Route("api/section-five")]
    public class SectionFiveController : ControllerBase
    {
        private readonly ISectionFiveRepository _repo;
        private readonly IMapper _mapper;
        public SectionFiveController(ISectionFiveRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SectionFiveDto>>> Get()
        {
            var items = await _repo.GetAsync();
            return Ok(_mapper.Map<IEnumerable<SectionFiveDto>>(items));
        }
    }

    [ApiController]
    [Route("api/section-six")]
    public class SectionSixController : ControllerBase
    {
        private readonly ISectionSixRepository _repo;
        private readonly IMapper _mapper;
        public SectionSixController(ISectionSixRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SectionSixDto>>> Get()
        {
            var items = await _repo.GetAsync();
            return Ok(_mapper.Map<IEnumerable<SectionSixDto>>(items));
        }
    }

    [ApiController]
    [Route("api/section-seven")]
    public class SectionSevenController : ControllerBase
    {
        private readonly ISectionSevenRepository _repo;
        private readonly IMapper _mapper;
        public SectionSevenController(ISectionSevenRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SectionSevenDto>>> Get()
        {
            var items = await _repo.GetAsync();
            return Ok(_mapper.Map<IEnumerable<SectionSevenDto>>(items));
        }
    }
}
