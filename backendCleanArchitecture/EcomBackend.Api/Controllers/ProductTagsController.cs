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
    [Route("api/product-tags")]
    public class ProductTagsController : ControllerBase
    {
        private readonly IProductTagsRepository _repo;
        private readonly IMapper _mapper;

        public ProductTagsController(IProductTagsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductTagDto>>(items);

            var columns = new[]
            {
                new { key = "productTagId", label = "ProductTagId" },
                new { key = "productId", label = "ProductId" },
                new { key = "productName", label = "ProductName" },
                new { key = "tagCode", label = "TagCode" },
                new { key = "tagLabel", label = "TagLabel" },
                new { key = "displayOrder", label = "DisplayOrder" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductTagDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductTagDto dto)
        {
            var entity = _mapper.Map<ProductTag>(dto);
            entity.ProductTagId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ProductTagId }, _mapper.Map<ProductTagDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ProductTagDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductTag>(dto);
            entity.ProductTagId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductTagDto>(updated));
        }
    }
}
