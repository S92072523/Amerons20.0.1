using AutoMapper;
using EcomBackend.Application.DTOs.Catalog;
using EcomBackend.Application.Interfaces.Catalog;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/departments")]
    public class DepartmentProductsController : ControllerBase
    {
        private readonly IDepartmentProductsRepository _repo;
        private readonly IMapper _mapper;

        public DepartmentProductsController(IDepartmentProductsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        // GET /api/departments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentProductDto>>> Get(
            [FromQuery] string? department = null,
            [FromQuery(Name = "category")] string? category = null)
        {
            var key = department ?? category;
            var items = await _repo.GetAsync(key);
            return Ok(_mapper.Map<IEnumerable<DepartmentProductDto>>(items));
        }

        // GET /api/departments/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<DepartmentProductDto>> GetById(System.Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();

            return Ok(_mapper.Map<DepartmentProductDto>(item));
        }
    }
}
