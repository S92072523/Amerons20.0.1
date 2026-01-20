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
    [Route("api/permissions")]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionsRepository _repo;
        private readonly IMapper _mapper;

        public PermissionsController(IPermissionsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<PermissionDto>>(items);

            var columns = new[]
            {
                new { key = "permissionId", label = "PermissionId" },
                new { key = "code", label = "Code" },
                new { key = "description", label = "Description" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<PermissionDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] PermissionDto dto)
        {
            var entity = _mapper.Map<Permission>(dto);
            entity.PermissionId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.PermissionId }, _mapper.Map<PermissionDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] PermissionDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<Permission>(dto);
            entity.PermissionId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<PermissionDto>(updated));
        }
    }
}
