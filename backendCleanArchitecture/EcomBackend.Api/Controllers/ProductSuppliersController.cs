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
    [Route("api/product-suppliers")]
    public class ProductSuppliersController : ControllerBase
    {
        private readonly IProductSuppliersRepository _repo;
        private readonly IMapper _mapper;

        public ProductSuppliersController(IProductSuppliersRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ProductSupplierDto>>(items);

            var columns = new[]
            {
                new { key = "productSupplierId", label = "ProductSupplierId" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "productName", label = "ProductName" },
                new { key = "organizationId", label = "OrganizationId" },
                new { key = "supplierName", label = "SupplierName" },
                new { key = "supplierSku", label = "SupplierSku" },
                new { key = "costPrice", label = "CostPrice" },
                new { key = "minimumOrderQuantity", label = "MinimumOrderQuantity" },
                new { key = "leadTimeDays", label = "LeadTimeDays" },
                new { key = "isPreferred", label = "IsPreferred" },
                new { key = "status", label = "Status" },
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
            return Ok(_mapper.Map<ProductSupplierDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ProductSupplierDto dto)
        {
            var entity = _mapper.Map<ProductSupplier>(dto);
            entity.ProductSupplierId = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ProductSupplierId }, _mapper.Map<ProductSupplierDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ProductSupplierDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ProductSupplier>(dto);
            entity.ProductSupplierId = id;
            entity.UpdatedAt = DateTime.UtcNow;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ProductSupplierDto>(updated));
        }
    }
}
