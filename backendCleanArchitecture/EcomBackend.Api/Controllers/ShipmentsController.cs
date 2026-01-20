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
    [Route("api/shipments")]
    public class ShipmentsController : ControllerBase
    {
        private readonly IShipmentsRepository _repo;
        private readonly IMapper _mapper;

        public ShipmentsController(IShipmentsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ShipmentDto>>(items);

            var columns = new[]
            {
                new { key = "shipmentId", label = "ShipmentId" },
                new { key = "orderId", label = "OrderId" },
                new { key = "orderNumber", label = "OrderNumber" },
                new { key = "warehouseId", label = "WarehouseId" },
                new { key = "warehouseName", label = "WarehouseName" },
                new { key = "shippingCarrierId", label = "ShippingCarrierId" },
                new { key = "shippingCarrierName", label = "ShippingCarrierName" },
                new { key = "serviceLevel", label = "ServiceLevel" },
                new { key = "trackingNumber", label = "TrackingNumber" },
                new { key = "status", label = "Status" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "deliveredAt", label = "DeliveredAt" },
                new { key = "incoterm", label = "Incoterm" },
                new { key = "declaredValue", label = "DeclaredValue" },
                new { key = "declaredCurrencyCode", label = "DeclaredCurrencyCode" },
                new { key = "transportMode", label = "TransportMode" },
                new { key = "portOfLoadingCode", label = "PortOfLoadingCode" },
                new { key = "portOfLoadingName", label = "PortOfLoadingName" },
                new { key = "portOfDischargeCode", label = "PortOfDischargeCode" },
                new { key = "portOfDischargeName", label = "PortOfDischargeName" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ShipmentDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ShipmentDto dto)
        {
            var entity = _mapper.Map<Shipment>(dto);
            entity.ShipmentId = Guid.NewGuid();
            // ensure IsActive defaults to true if not provided
            if (dto == null)
            {
                return BadRequest();
            }
            entity.IsActive = dto.IsActive;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ShipmentId }, _mapper.Map<ShipmentDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ShipmentDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<Shipment>(dto);
            entity.ShipmentId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ShipmentDto>(updated));
        }
    }
}
