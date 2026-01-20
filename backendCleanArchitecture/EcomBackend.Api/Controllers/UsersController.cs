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
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUsersRepository _repo;
        private readonly IMapper _mapper;

        public UsersController(IUsersRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<UserDto>>(items);

            var columns = new[]
            {
                new { key = "userId", label = "UserId" },
                new { key = "organizationId", label = "OrganizationId" },
                new { key = "organizationName", label = "OrganizationName" },
                new { key = "email", label = "Email" },
                new { key = "phonePrimaryE164", label = "PhonePrimaryE164" },
                new { key = "phoneSecondaryE164", label = "PhoneSecondaryE164" },
                new { key = "givenName", label = "GivenName" },
                new { key = "familyName", label = "FamilyName" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "updatedAt", label = "UpdatedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<UserDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] UserDto dto)
        {
            var entity = _mapper.Map<User>(dto);
            entity.UserId = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.UserId }, _mapper.Map<UserDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] UserDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<User>(dto);
            entity.UserId = id;
            entity.CreatedAt = existing.CreatedAt;
            entity.UpdatedAt = DateTime.UtcNow;

            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return NotFound();

            return Ok(_mapper.Map<UserDto>(updated));
        }
    }
}
