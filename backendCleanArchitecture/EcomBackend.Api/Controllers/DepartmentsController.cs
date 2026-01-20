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
    [Route("api/departments-catalog")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentsRepository _repo;
        private readonly IMapper _mapper;

        public DepartmentsController(IDepartmentsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<DepartmentDto>>(items);

            var columns = new[]
            {
                new { key = "departmentId", label = "DepartmentId" },
                new { key = "name", label = "Name" },
                new { key = "slug", label = "Slug" },
                new { key = "displayOrder", label = "DisplayOrder" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<DepartmentDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] DepartmentDto dto)
        {
            if (dto == null) return BadRequest("Department data is required");
            
            var entity = _mapper.Map<Department>(dto);
            var id = await _repo.CreateAsync(entity);
            
            var created = await _repo.GetByIdAsync(id);
            return CreatedAtAction(nameof(GetById), new { id }, _mapper.Map<DepartmentDto>(created));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] DepartmentDto dto)
        {
            if (dto == null) return BadRequest("Department data is required");
            
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<Department>(dto);
            entity.DepartmentId = id;
            
            await _repo.UpdateAsync(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _repo.DeleteAsync(id);
            return NoContent();
        }
    }
}
