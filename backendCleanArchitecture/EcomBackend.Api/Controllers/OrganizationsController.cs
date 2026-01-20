using AutoMapper;
using EcomBackend.Application.DTOs.System;
using EcomBackend.Application.Interfaces.System;
using EcomBackend.Domain.Entities.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/organizations")]
    public class OrganizationsController : ControllerBase
    {
        private readonly IOrganizationRepository _repo;
        private readonly IMapper _mapper;

        public OrganizationsController(IOrganizationRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<OrganizationDto>>(items);

            // keys are camelCase to match System.Text.Json serializer output
            var columns = new[]
            {
                new { key = "organizationId", label = "OrganizationId" },
                new { key = "organizationType", label = "OrganizationType" },
                new { key = "legalName", label = "LegalName" },
                new { key = "displayName", label = "DisplayName" },
                new { key = "countryCode", label = "CountryCode" },
                new { key = "isActive", label = "IsActive" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "updatedAt", label = "UpdatedAt" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<OrganizationDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] OrganizationDto dto)
        {
            var entity = _mapper.Map<Organization>(dto);
            entity.OrganizationId = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.OrganizationId }, _mapper.Map<OrganizationDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] OrganizationDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            // Map DTO to entity, preserving the ID and created timestamp
            var entity = _mapper.Map<Organization>(dto);
            entity.OrganizationId = id;
            entity.CreatedAt = existing.CreatedAt;
            entity.UpdatedAt = DateTime.UtcNow;

            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return NotFound();

            return Ok(_mapper.Map<OrganizationDto>(updated));
        }
    }
}
