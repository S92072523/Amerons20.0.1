using AutoMapper;
using EcomBackend.Application.DTOs.Security;
using EcomBackend.Application.Interfaces.Security;
using EcomBackend.Domain.Entities.Security;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/roles")]
    public class RolesController : ControllerBase
    {
        private readonly IRolesRepository _repo;
        private readonly IMapper _mapper;

        public RolesController(IRolesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<RoleDto>>(items);

            var columns = new[]
            {
                new { key = "roleId", label = "RoleId" },
                new { key = "organizationScopeId", label = "OrganizationScopeId" },
                new { key = "organizationName", label = "OrganizationName" },
                new { key = "name", label = "Name" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<RoleDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] RoleDto dto)
        {
            var entity = _mapper.Map<Role>(dto);
            entity.RoleId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.RoleId }, _mapper.Map<RoleDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] RoleDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<Role>(dto);
            entity.RoleId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<RoleDto>(updated));
        }
    }
}
