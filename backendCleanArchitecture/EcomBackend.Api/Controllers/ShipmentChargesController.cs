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
    [Route("api/shipment-charges")]
    public class ShipmentChargesController : ControllerBase
    {
        private readonly IShipmentChargesRepository _repo;
        private readonly IMapper _mapper;

        public ShipmentChargesController(IShipmentChargesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ShipmentChargeDto>>(items);

            var columns = new[]
            {
                new { key = "shipmentChargeId", label = "ShipmentChargeId" },
                new { key = "shipmentId", label = "ShipmentId" },
                new { key = "shipmentNumber", label = "ShipmentNumber" },
                new { key = "shippingChargeTypeId", label = "ShippingChargeTypeId" },
                new { key = "chargeTypeCode", label = "ChargeTypeCode" },
                new { key = "chargeTypeName", label = "ChargeTypeName" },
                new { key = "amount", label = "Amount" },
                new { key = "currencyCode", label = "CurrencyCode" },
                new { key = "description", label = "Description" },
                new { key = "isCustomerCharge", label = "IsCustomerCharge" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ShipmentChargeDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ShipmentChargeDto dto)
        {
            var entity = _mapper.Map<ShipmentCharge>(dto);
            entity.ShipmentChargeId = Guid.NewGuid();
            if (dto == null) return BadRequest();
            entity.IsActive = dto.IsActive;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ShipmentChargeId }, _mapper.Map<ShipmentChargeDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ShipmentChargeDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ShipmentCharge>(dto);
            entity.ShipmentChargeId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ShipmentChargeDto>(updated));
        }
    }
}
