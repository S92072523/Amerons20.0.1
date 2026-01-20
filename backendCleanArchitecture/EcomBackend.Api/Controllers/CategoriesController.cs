using AutoMapper;
using EcomBackend.Application.DTOs.Catalog;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoriesRepository _repo;
        private readonly IMapper _mapper;

        public CategoriesController(ICategoriesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public class SetActiveDto { public bool IsActive { get; set; } }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<CategoryDto>>(items);

            var columns = new[]
            {
                new { key = "categoryId", label = "CategoryId" },
                new { key = "departmentId", label = "DepartmentId" },
                new { key = "title", label = "Title" },
                new { key = "departmentName", label = "DepartmentName" },
                new { key = "parentCategoryId", label = "ParentCategoryId" },
                new { key = "name", label = "Name" },
                new { key = "slug", label = "Slug" },
                new { key = "displayOrder", label = "DisplayOrder" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<CategoryDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CategoryDto dto)
        {
            var entity = _mapper.Map<Category>(dto);
            entity.CategoryId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.CategoryId }, _mapper.Map<CategoryDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] CategoryDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<Category>(dto);
            entity.CategoryId = id;

            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return NotFound();

            return Ok(_mapper.Map<CategoryDto>(updated));
        }

        [HttpPost("{id:guid}/set-active")]
        public async Task<ActionResult> SetActiveCascade(Guid id, [FromBody] SetActiveDto dto)
        {
            // Call repository method that executes the Catalog.SetCategoryActive_Cascade stored procedure
            await _repo.SetCategoryActiveCascadeAsync(id, dto.IsActive);
            return NoContent();
        }
    }
}
