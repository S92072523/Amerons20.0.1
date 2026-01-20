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
    [Route("api/shipping-rate-quote-charges")]
    public class ShippingRateQuoteChargesController : ControllerBase
    {
        private readonly IShippingRateQuoteChargesRepository _repo;
        private readonly IMapper _mapper;

        public ShippingRateQuoteChargesController(IShippingRateQuoteChargesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ShippingRateQuoteChargeDto>>(items);

            var columns = new[]
            {
                new { key = "shippingRateQuoteChargeId", label = "ShippingRateQuoteChargeId" },
                new { key = "shippingRateQuoteId", label = "ShippingRateQuoteId" },
                new { key = "shippingChargeTypeId", label = "ShippingChargeTypeId" },
                new { key = "amount", label = "Amount" },
                new { key = "currencyCode", label = "CurrencyCode" },
                new { key = "description", label = "Description" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ShippingRateQuoteChargeDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ShippingRateQuoteChargeDto dto)
        {
            var entity = _mapper.Map<ShippingRateQuoteCharge>(dto);
            entity.ShippingRateQuoteChargeId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ShippingRateQuoteChargeId }, _mapper.Map<ShippingRateQuoteChargeDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ShippingRateQuoteChargeDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ShippingRateQuoteCharge>(dto);
            entity.ShippingRateQuoteChargeId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ShippingRateQuoteChargeDto>(updated));
        }
    }
}
