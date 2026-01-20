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
    [Route("api/product-attribute-definitions")]
    public class ProductAttributeDefinitionsController : ControllerBase
    {
        private readonly IProductAttributeDefinitionsRepository _repo;
        private readonly IMapper _mapper;

        public ProductAttributeDefinitionsController(IProductAttributeDefinitionsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductAttributeDefinitionDto>>(items);

            var columns = new[]
            {
                new { key = "productAttributeDefinitionId", label = "ProductAttributeDefinitionId" },
                new { key = "code", label = "Code" },
                new { key = "name", label = "Name" },
                new { key = "dataType", label = "DataType" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductAttributeDefinitionDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductAttributeDefinitionDto dto)
        {
            var entity = _mapper.Map<ProductAttributeDefinition>(dto);
            entity.ProductAttributeDefinitionId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ProductAttributeDefinitionId }, _mapper.Map<ProductAttributeDefinitionDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ProductAttributeDefinitionDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductAttributeDefinition>(dto);
            entity.ProductAttributeDefinitionId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductAttributeDefinitionDto>(updated));
        }
    }
}
