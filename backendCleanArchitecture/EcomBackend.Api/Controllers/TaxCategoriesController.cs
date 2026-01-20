using AutoMapper;
using EcomBackend.Application.DTOs.Pricing;
using EcomBackend.Application.Interfaces.Pricing;
using EcomBackend.Domain.Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/tax-categories")]
    public class TaxCategoriesController : ControllerBase
    {
        private readonly ITaxCategoriesRepository _repo;
        private readonly IMapper _mapper;

        public TaxCategoriesController(ITaxCategoriesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<TaxCategoryDto>>(items);

            var columns = new[]
            {
                new { key = "taxCategoryId", label = "TaxCategoryId" },
                new { key = "code", label = "Code" },
                new { key = "description", label = "Description" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] TaxCategoryDto dto)
        {
            var entity = _mapper.Map<TaxCategory>(dto);
            entity.TaxCategoryId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.TaxCategoryId }, _mapper.Map<TaxCategoryDto>(created));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<TaxCategoryDto>(entity));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] TaxCategoryDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<TaxCategory>(dto);
            entity.TaxCategoryId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<TaxCategoryDto>(updated));
        }
    }
}
