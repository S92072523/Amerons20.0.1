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
    [Route("api/shipment-items")]
    public class ShipmentItemsController : ControllerBase
    {
        private readonly IShipmentItemsRepository _repo;
        private readonly IMapper _mapper;

        public ShipmentItemsController(IShipmentItemsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ShipmentItemDto>>(items);

            var columns = new[]
            {
                new { key = "shipmentId", label = "ShipmentId" },
                new { key = "shipmentNumber", label = "ShipmentNumber" },
                new { key = "orderId", label = "OrderId" },
                new { key = "orderNumber", label = "OrderNumber" },
                new { key = "orderLineNumber", label = "OrderLineNumber" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "productName", label = "ProductName" },
                new { key = "quantity", label = "Quantity" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{shipmentId:guid}/{orderId:guid}/{orderLineNumber:int}")]
        public async Task<ActionResult> GetById(Guid shipmentId, Guid orderId, int orderLineNumber)
        {
            var item = await _repo.GetByIdAsync(shipmentId, orderId, orderLineNumber);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ShipmentItemDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ShipmentItemDto dto)
        {
            var entity = _mapper.Map<ShipmentItem>(dto);
            if (dto == null) return BadRequest();
            entity.IsActive = dto.IsActive;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), null, _mapper.Map<ShipmentItemDto>(created));
        }

        [HttpPut("{shipmentId:guid}/{orderId:guid}/{orderLineNumber:int}")]
        public async Task<ActionResult> Update(Guid shipmentId, Guid orderId, int orderLineNumber, [FromBody] ShipmentItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(shipmentId, orderId, orderLineNumber);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ShipmentItem>(dto);
            entity.ShipmentId = shipmentId;
            entity.OrderId = orderId;
            entity.OrderLineNumber = orderLineNumber;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ShipmentItemDto>(updated));
        }
    }
}
