using AutoMapper;
using EcomBackend.Application.DTOs.Content;
using EcomBackend.Application.Interfaces.Content;
using EcomBackend.Domain.Entities.Content;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/collections")]
    public class CollectionsController : ControllerBase
    {
        private readonly ICollectionsRepository _repo;
        private readonly IMapper _mapper;

        public CollectionsController(ICollectionsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<CollectionDto>>(items);

            var columns = new[]
            {
                new { key = "collectionId", label = "CollectionId" },
                new { key = "slug", label = "Slug" },
                new { key = "name", label = "Name" },
                new { key = "description", label = "Description" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CollectionDto dto)
        {
            var entity = _mapper.Map<Collection>(dto);
            entity.CollectionId = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.CollectionId }, _mapper.Map<CollectionDto>(created));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<CollectionDto>(entity));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] CollectionDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<Collection>(dto);
            entity.CollectionId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<CollectionDto>(updated));
        }
    }
}
