using AutoMapper;
using EcomBackend.Application.DTOs.Inventory;
using EcomBackend.Application.Interfaces.Inventory;
using EcomBackend.Domain.Entities.Inventory;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/stock-items")]
    public class StockItemsController : ControllerBase
    {
        private readonly IStockItemsRepository _repo;
        private readonly IMapper _mapper;

        public StockItemsController(IStockItemsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<StockItemDto>>(items);

            var columns = new[]
            {
                new { key = "warehouseId", label = "WarehouseId" },
                new { key = "warehouseName", label = "WarehouseName" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "productName", label = "ProductName" },
                new { key = "onHandQuantity", label = "OnHandQuantity" },
                new { key = "reservedQuantity", label = "ReservedQuantity" },
                new { key = "safetyStockQuantity", label = "SafetyStockQuantity" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{warehouseId:guid}/{productVariantId:guid}")]
        public async Task<ActionResult> GetById(Guid warehouseId, Guid productVariantId)
        {
            var item = await _repo.GetByIdAsync(warehouseId, productVariantId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<StockItemDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] StockItemDto dto)
        {
            var entity = _mapper.Map<StockItem>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { warehouseId = created.WarehouseId, productVariantId = created.ProductVariantId }, _mapper.Map<StockItemDto>(created));
        }

        [HttpPut("{warehouseId:guid}/{productVariantId:guid}")]
        public async Task<ActionResult> Update(Guid warehouseId, Guid productVariantId, [FromBody] StockItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(warehouseId, productVariantId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<StockItem>(dto);
            entity.WarehouseId = warehouseId;
            entity.ProductVariantId = productVariantId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<StockItemDto>(updated));
        }
    }
}
