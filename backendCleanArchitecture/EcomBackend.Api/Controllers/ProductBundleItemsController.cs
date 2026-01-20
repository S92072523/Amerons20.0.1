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
    [Route("api/product-bundle-items")]
    public class ProductBundleItemsController : ControllerBase
    {
        private readonly IProductBundleItemsRepository _repo;
        private readonly IMapper _mapper;

        public ProductBundleItemsController(IProductBundleItemsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductBundleItemDto>>(items);

            var columns = new[]
            {
                new { key = "productBundleId", label = "ProductBundleId" },
                new { key = "bundleName", label = "Bundle" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "Variant SKU" },
                new { key = "productName", label = "Product" },
                new { key = "quantity", label = "Quantity" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{productBundleId:guid}/{productVariantId:guid}")]
        public async Task<ActionResult> GetById(Guid productBundleId, Guid productVariantId)
        {
            var item = await _repo.GetByIdAsync(productBundleId, productVariantId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductBundleItemDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductBundleItemDto dto)
        {
            var entity = _mapper.Map<ProductBundleItem>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { bundleId = created.ProductBundleId, variantId = created.ProductVariantId }, _mapper.Map<ProductBundleItemDto>(created));
        }

        [HttpPut("{productBundleId:guid}/{productVariantId:guid}")]
        public async Task<ActionResult> Update(Guid productBundleId, Guid productVariantId, [FromBody] ProductBundleItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(productBundleId, productVariantId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductBundleItem>(dto);
            entity.ProductBundleId = productBundleId;
            entity.ProductVariantId = productVariantId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductBundleItemDto>(updated));
        }
    }
}
