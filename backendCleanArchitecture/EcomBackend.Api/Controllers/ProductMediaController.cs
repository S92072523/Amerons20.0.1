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
    [Route("api/product-media")]
    public class ProductMediaController : ControllerBase
    {
        private readonly IProductMediaRepository _repo;
        private readonly IMapper _mapper;

        public ProductMediaController(IProductMediaRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductMediaDto>>(items);

            var columns = new[]
            {
                new { key = "productMediaId", label = "ProductMediaId" },
                new { key = "productId", label = "ProductId" },
                new { key = "productName", label = "ProductName" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "mediaType", label = "MediaType" },
                new { key = "url", label = "Url" },
                new { key = "altText", label = "AltText" },
                new { key = "sortOrder", label = "SortOrder" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductMediaDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductMediaDto dto)
        {
            var entity = _mapper.Map<ProductMedia>(dto);
            entity.ProductMediaId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ProductMediaId }, _mapper.Map<ProductMediaDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ProductMediaDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductMedia>(dto);
            entity.ProductMediaId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductMediaDto>(updated));
        }
    }
}
