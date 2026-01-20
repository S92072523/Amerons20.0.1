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
    [Route("api/product-category-placements")]
    public class ProductCategoryPlacementsController : ControllerBase
    {
        private readonly IProductCategoryPlacementsRepository _repo;
        private readonly IMapper _mapper;

        public ProductCategoryPlacementsController(IProductCategoryPlacementsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductCategoryPlacementDto>>(items);

            var columns = new[]
            {
                new { key = "productId", label = "ProductId" },
                new { key = "productName", label = "ProductName" },
                new { key = "categoryId", label = "CategoryId" },
                new { key = "categoryName", label = "CategoryName" },
                new { key = "departmentId", label = "DepartmentId" },
                new { key = "departmentName", label = "DepartmentName" },
                new { key = "isPrimary", label = "IsPrimary" },
                new { key = "rowNumber", label = "RowNumber" },
                new { key = "columnNumber", label = "ColumnNumber" },
                new { key = "displayOrder", label = "DisplayOrder" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{productId:guid}/{categoryId:guid}")]
        public async Task<ActionResult> GetById(Guid productId, Guid categoryId)
        {
            var item = await _repo.GetByIdAsync(productId, categoryId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ProductCategoryPlacementDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductCategoryPlacementDto dto)
        {
            var entity = _mapper.Map<ProductCategoryPlacement>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { productId = created.ProductId, categoryId = created.CategoryId }, _mapper.Map<ProductCategoryPlacementDto>(created));
        }

        [HttpPut("{productId:guid}/{categoryId:guid}")]
        public async Task<ActionResult> Update(Guid productId, Guid categoryId, [FromBody] ProductCategoryPlacementDto dto)
        {
            var existing = await _repo.GetByIdAsync(productId, categoryId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductCategoryPlacement>(dto);
            entity.ProductId = productId;
            entity.CategoryId = categoryId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductCategoryPlacementDto>(updated));
        }
    }
}
