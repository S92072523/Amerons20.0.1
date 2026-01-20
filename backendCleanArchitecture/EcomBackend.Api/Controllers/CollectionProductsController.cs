using AutoMapper;
using EcomBackend.Application.DTOs.Content;
using EcomBackend.Application.Interfaces.Content;
using EcomBackend.Domain.Entities.Content;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/collection-products")]
    public class CollectionProductsController : ControllerBase
    {
        private readonly ICollectionProductsRepository _repo;
        private readonly IMapper _mapper;

        public CollectionProductsController(ICollectionProductsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<CollectionProductDto>>(items);

            var columns = new[]
            {
                new { key = "collectionProductId", label = "CollectionProductId" },
                new { key = "collectionId", label = "CollectionId" },
                new { key = "collectionName", label = "CollectionName" },
                new { key = "productId", label = "ProductId" },
                new { key = "productName", label = "ProductName" },
                new { key = "sortOrder", label = "SortOrder" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{collectionId:guid}/{productId:guid}")]
        public async Task<ActionResult> GetById(Guid collectionId, Guid productId)
        {
            var item = await _repo.GetByIdAsync(collectionId, productId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<CollectionProductDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CollectionProductDto dto)
        {
            var entity = _mapper.Map<CollectionProduct>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { collectionId = created.CollectionId, productId = created.ProductId }, _mapper.Map<CollectionProductDto>(created));
        }

        [HttpPut("{collectionId:guid}/{productId:guid}")]
        public async Task<ActionResult> Update(Guid collectionId, Guid productId, [FromBody] CollectionProductDto dto)
        {
            var existing = await _repo.GetByIdAsync(collectionId, productId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<CollectionProduct>(dto);
            entity.CollectionId = collectionId;
            entity.ProductId = productId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<CollectionProductDto>(updated));
        }
    }
}
