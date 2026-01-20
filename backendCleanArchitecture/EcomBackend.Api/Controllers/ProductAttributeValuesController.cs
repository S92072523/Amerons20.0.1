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
    [Route("api/product-attribute-values")]
    public class ProductAttributeValuesController : ControllerBase
    {
        private readonly IProductAttributeValuesRepository _repo;
        private readonly IMapper _mapper;

        public ProductAttributeValuesController(IProductAttributeValuesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductAttributeValueDto>>(items);

            var columns = new[]
            {
                new { key = "productAttributeValueId", label = "ProductAttributeValueId" },
                new { key = "productAttributeDefinitionId", label = "ProductAttributeDefinitionId" },
                new { key = "attributeCode", label = "AttributeCode" },
                new { key = "attributeName", label = "AttributeName" },
                new { key = "productId", label = "ProductId" },
                new { key = "productName", label = "ProductName" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "valueText", label = "ValueText" },
                new { key = "valueNumber", label = "ValueNumber" },
                new { key = "valueBit", label = "ValueBit" },
                new { key = "valueDate", label = "ValueDate" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductAttributeValueDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductAttributeValueDto dto)
        {
            var entity = _mapper.Map<ProductAttributeValue>(dto);
            entity.ProductAttributeValueId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ProductAttributeValueId }, _mapper.Map<ProductAttributeValueDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ProductAttributeValueDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductAttributeValue>(dto);
            entity.ProductAttributeValueId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductAttributeValueDto>(updated));
        }
    }
}
