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
    [Route("api/product-bundles")]
    public class ProductBundlesController : ControllerBase
    {
        private readonly IProductBundlesRepository _repo;
        private readonly IMapper _mapper;

        public ProductBundlesController(IProductBundlesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductBundleDto>>(items);

            var columns = new[]
            {
                new { key = "productBundleId", label = "ProductBundleId" },
                new { key = "productId", label = "ProductId" },
                new { key = "productName", label = "ProductName" },
                new { key = "name", label = "BundleName" },
                new { key = "itemCount", label = "ItemCount" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductBundleDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductBundleDto dto)
        {
            var entity = _mapper.Map<ProductBundle>(dto);
            entity.ProductBundleId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ProductBundleId }, _mapper.Map<ProductBundleDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ProductBundleDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductBundle>(dto);
            entity.ProductBundleId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductBundleDto>(updated));
        }
    }
}
