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
    [Route("api/role-permissions")]
    public class RolePermissionsController : ControllerBase
    {
        private readonly IRolePermissionsRepository _repo;
        private readonly IMapper _mapper;

        public RolePermissionsController(IRolePermissionsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<RolePermissionDto>>(items);

            var columns = new[]
            {
                new { key = "rolePermissionId", label = "RolePermissionId" },
                new { key = "roleId", label = "RoleId" },
                new { key = "roleName", label = "RoleName" },
                new { key = "organizationScopeId", label = "OrganizationScopeId" },
                new { key = "organizationName", label = "OrganizationName" },
                new { key = "permissionId", label = "PermissionId" },
                new { key = "permissionCode", label = "PermissionCode" },
                new { key = "permissionDescription", label = "PermissionDescription" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{roleId:guid}/{permissionId:guid}")]
        public async Task<ActionResult> GetById(Guid roleId, Guid permissionId)
        {
            var item = await _repo.GetByIdAsync(roleId, permissionId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<RolePermissionDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] RolePermissionDto dto)
        {
            var entity = _mapper.Map<RolePermission>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { roleId = created.RoleId, permissionId = created.PermissionId }, _mapper.Map<RolePermissionDto>(created));
        }

        [HttpPut("{roleId:guid}/{permissionId:guid}")]
        public async Task<ActionResult> Update(Guid roleId, Guid permissionId, [FromBody] RolePermissionDto dto)
        {
            var existing = await _repo.GetByIdAsync(roleId, permissionId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<RolePermission>(dto);
            entity.RoleId = roleId;
            entity.PermissionId = permissionId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<RolePermissionDto>(updated));
        }
    }
}
