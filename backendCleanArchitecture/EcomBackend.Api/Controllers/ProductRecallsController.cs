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
    [Route("api/product-recalls")]
    public class ProductRecallsController : ControllerBase
    {
        private readonly IProductRecallsRepository _repo;
        private readonly IMapper _mapper;

        public ProductRecallsController(IProductRecallsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductRecallDto>>(items);

            var columns = new[]
            {
                new { key = "productRecallId", label = "ProductRecallId" },
                new { key = "recallCode", label = "RecallCode" },
                new { key = "title", label = "Title" },
                new { key = "description", label = "Description" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "lotId", label = "LotId" },
                new { key = "lotNumber", label = "LotNumber" },
                new { key = "status", label = "Status" },
                new { key = "initiatedBy", label = "InitiatedBy" },
                new { key = "initiatedAt", label = "InitiatedAt" },
                new { key = "closedAt", label = "ClosedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductRecallDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductRecallDto dto)
        {
            var entity = _mapper.Map<ProductRecall>(dto);
            entity.ProductRecallId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ProductRecallId }, _mapper.Map<ProductRecallDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ProductRecallDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductRecall>(dto);
            entity.ProductRecallId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductRecallDto>(updated));
        }
    }
}
