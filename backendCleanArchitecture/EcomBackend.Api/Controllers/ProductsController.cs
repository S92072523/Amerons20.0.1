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
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductsRepository _repo;
        private readonly IMapper _mapper;

        public ProductsController(IProductsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductDto>>(items);

            var columns = new[]
            {
                new { key = "productId", label = "Product ID" },
                new { key = "skuRoot", label = "SKU Root" },
                new { key = "slug", label = "Slug" },
                new { key = "name", label = "Name" },
                new { key = "status", label = "Status" },
                new { key = "taxCategoryId", label = "Tax Category ID" },
                new { key = "taxCategoryCode", label = "Tax Category" },
                new { key = "productTypeId", label = "Product Type ID" },
                new { key = "productTypeName", label = "Product Type" },
                new { key = "categoryId", label = "Category ID" },
                new { key = "categoryName", label = "Category" },
                new { key = "countryOfOriginCode", label = "Country" },
                new { key = "unitOfMeasure", label = "Unit" },
                new { key = "createdAt", label = "Created" },
                new { key = "updatedAt", label = "Updated" },
                new { key = "isActive", label = "Active" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<ProductDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductDto dto)
        {
            var entity = _mapper.Map<Product>(dto);
            entity.ProductId = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ProductId }, _mapper.Map<ProductDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ProductDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            // Map DTO to entity, preserving the ID and created timestamp
            var entity = _mapper.Map<Product>(dto);
            entity.ProductId = id;
            entity.CreatedAt = existing.CreatedAt;
            entity.UpdatedAt = DateTime.UtcNow;

            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return NotFound();

            return Ok(_mapper.Map<ProductDto>(updated));
        }
    }
}
