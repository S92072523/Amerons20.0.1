using AutoMapper;
using EcomBackend.Application.DTOs.Operations;
using EcomBackend.Application.Interfaces.Operations;
using EcomBackend.Domain.Entities.Operations;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/document-links")]
    public class DocumentLinksController : ControllerBase
    {
        private readonly IDocumentLinksRepository _repo;
        private readonly IMapper _mapper;

        public DocumentLinksController(IDocumentLinksRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<DocumentLinkDto>>(items);

            var columns = new[]
            {
                new { key = "documentLinkId", label = "DocumentLinkId" },
                new { key = "ownerType", label = "OwnerType" },
                new { key = "ownerId", label = "OwnerId" },
                new { key = "kind", label = "Kind" },
                new { key = "url", label = "Url" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<DocumentLinkDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] DocumentLinkDto dto)
        {
            var entity = _mapper.Map<DocumentLink>(dto);
            entity.DocumentLinkId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.DocumentLinkId }, _mapper.Map<DocumentLinkDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] DocumentLinkDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<DocumentLink>(dto);
            entity.DocumentLinkId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<DocumentLinkDto>(updated));
        }
    }
}
