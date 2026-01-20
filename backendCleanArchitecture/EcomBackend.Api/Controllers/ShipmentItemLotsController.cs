using AutoMapper;
using EcomBackend.Application.DTOs.Shipping;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/shipment-item-lots")]
    public class ShipmentItemLotsController : ControllerBase
    {
        private readonly IShipmentItemLotsRepository _repo;
        private readonly IMapper _mapper;

        public ShipmentItemLotsController(IShipmentItemLotsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ShipmentItemLotDto>>(items);

            var columns = new[]
            {
                new { key = "shipmentId", label = "ShipmentId" },
                new { key = "shipmentNumber", label = "ShipmentNumber" },
                new { key = "orderId", label = "OrderId" },
                new { key = "orderLineNumber", label = "OrderLineNumber" },
                new { key = "lotId", label = "LotId" },
                new { key = "lotNumber", label = "LotNumber" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "productName", label = "ProductName" },
                new { key = "quantity", label = "Quantity" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{shipmentId:guid}/{orderId:guid}/{orderLineNumber:int}/{lotId:guid}")]
        public async Task<ActionResult> GetById(Guid shipmentId, Guid orderId, int orderLineNumber, Guid lotId)
        {
            var item = await _repo.GetByIdAsync(shipmentId, orderId, orderLineNumber, lotId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ShipmentItemLotDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ShipmentItemLotDto dto)
        {
            var entity = _mapper.Map<ShipmentItemLot>(dto);
            if (dto == null) return BadRequest();
            entity.IsActive = dto.IsActive;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), null, _mapper.Map<ShipmentItemLotDto>(created));
        }

        [HttpPut("{shipmentId:guid}/{orderId:guid}/{orderLineNumber:int}/{lotId:guid}")]
        public async Task<ActionResult> Update(Guid shipmentId, Guid orderId, int orderLineNumber, Guid lotId, [FromBody] ShipmentItemLotDto dto)
        {
            var existing = await _repo.GetByIdAsync(shipmentId, orderId, orderLineNumber, lotId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ShipmentItemLot>(dto);
            entity.ShipmentId = shipmentId;
            entity.OrderId = orderId;
            entity.OrderLineNumber = orderLineNumber;
            entity.LotId = lotId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ShipmentItemLotDto>(updated));
        }
    }
}
