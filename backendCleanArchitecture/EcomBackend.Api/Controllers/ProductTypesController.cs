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
    [Route("api/product-types")]
    public class ProductTypesController : ControllerBase
    {
        private readonly IProductTypesRepository _repo;
        private readonly IMapper _mapper;

        public ProductTypesController(IProductTypesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductTypeDto>>(items);

            var columns = new[]
            {
                new { key = "productTypeId", label = "ProductTypeId" },
                new { key = "code", label = "Code" },
                new { key = "name", label = "Name" },
                new { key = "description", label = "Description" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductTypeDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductTypeDto dto)
        {
            var entity = _mapper.Map<ProductType>(dto);
            entity.ProductTypeId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ProductTypeId }, _mapper.Map<ProductTypeDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ProductTypeDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductType>(dto);
            entity.ProductTypeId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductTypeDto>(updated));
        }
    }
}
