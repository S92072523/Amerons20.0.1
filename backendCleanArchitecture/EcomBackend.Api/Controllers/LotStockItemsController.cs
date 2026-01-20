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
    [Route("api/lot-stock-items")]
    public class LotStockItemsController : ControllerBase
    {
        private readonly ILotStockItemsRepository _repo;
        private readonly IMapper _mapper;

        public LotStockItemsController(ILotStockItemsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<LotStockItemDto>>(items);

            var columns = new[]
            {
                new { key = "warehouseId", label = "WarehouseId" },
                new { key = "warehouseName", label = "WarehouseName" },
                new { key = "lotId", label = "LotId" },
                new { key = "lotNumber", label = "LotNumber" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "productName", label = "ProductName" },
                new { key = "onHandQuantity", label = "OnHandQuantity" },
                new { key = "reservedQuantity", label = "ReservedQuantity" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{warehouseId:guid}/{lotId:guid}")]
        public async Task<ActionResult> GetById(Guid warehouseId, Guid lotId)
        {
            var item = await _repo.GetByIdAsync(warehouseId, lotId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<LotStockItemDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] LotStockItemDto dto)
        {
            var entity = _mapper.Map<LotStockItem>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { warehouseId = created.WarehouseId, lotId = created.LotId }, _mapper.Map<LotStockItemDto>(created));
        }

        [HttpPut("{warehouseId:guid}/{lotId:guid}")]
        public async Task<ActionResult> Update(Guid warehouseId, Guid lotId, [FromBody] LotStockItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(warehouseId, lotId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<LotStockItem>(dto);
            entity.WarehouseId = warehouseId;
            entity.LotId = lotId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<LotStockItemDto>(updated));
        }
    }
}
