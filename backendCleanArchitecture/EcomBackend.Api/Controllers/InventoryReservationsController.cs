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
    [Route("api/inventory-reservations")]
    public class InventoryReservationsController : ControllerBase
    {
        private readonly IInventoryReservationsRepository _repo;
        private readonly IMapper _mapper;

        public InventoryReservationsController(IInventoryReservationsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<InventoryReservationDto>>(items);

            var columns = new[]
            {
                new { key = "inventoryReservationId", label = "InventoryReservationId" },
                new { key = "warehouseId", label = "WarehouseId" },
                new { key = "warehouseName", label = "WarehouseName" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "productName", label = "ProductName" },
                new { key = "orderId", label = "OrderId" },
                new { key = "quantity", label = "Quantity" },
                new { key = "purpose", label = "Purpose" },
                new { key = "expiresAt", label = "ExpiresAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<InventoryReservationDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] InventoryReservationDto dto)
        {
            var entity = _mapper.Map<InventoryReservation>(dto);
            entity.InventoryReservationId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.InventoryReservationId }, _mapper.Map<InventoryReservationDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] InventoryReservationDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<InventoryReservation>(dto);
            entity.InventoryReservationId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<InventoryReservationDto>(updated));
        }
    }
}
