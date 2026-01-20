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
    [Route("api/product-variants")]
    public class ProductVariantsController : ControllerBase
    {
        private readonly IProductVariantsRepository _repo;
        private readonly IMapper _mapper;

        public ProductVariantsController(IProductVariantsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductVariantDto>>(items);

            var columns = new[]
            {
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "productId", label = "ProductId" },
                new { key = "productName", label = "ProductName" },
                new { key = "sku", label = "Sku" },
                new { key = "barcode", label = "Barcode" },
                new { key = "colorName", label = "ColorName" },
                new { key = "colorHex", label = "ColorHex" },
                new { key = "status", label = "Status" },
                new { key = "madeToOrder", label = "MadeToOrder" },
                new { key = "leadTimeDays", label = "LeadTimeDays" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "updatedAt", label = "UpdatedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductVariantDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductVariantDto dto)
        {
            var entity = _mapper.Map<ProductVariant>(dto);
            entity.ProductVariantId = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ProductVariantId }, _mapper.Map<ProductVariantDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ProductVariantDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductVariant>(dto);
            entity.ProductVariantId = id;
            entity.UpdatedAt = DateTime.UtcNow;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductVariantDto>(updated));
        }
    }
}
