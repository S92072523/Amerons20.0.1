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
    [Route("api/shipping-rate-quotes")]
    public class ShippingRateQuotesController : ControllerBase
    {
        private readonly IShippingRateQuotesRepository _repo;
        private readonly IMapper _mapper;

        public ShippingRateQuotesController(IShippingRateQuotesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ShippingRateQuoteDto>>(items);

            var columns = new[]
            {
                new { key = "shippingRateQuoteId", label = "ShippingRateQuoteId" },
                new { key = "orderId", label = "OrderId" },
                new { key = "orderNumber", label = "OrderNumber" },
                new { key = "shippingCarrierId", label = "ShippingCarrierId" },
                new { key = "carrierName", label = "CarrierName" },
                new { key = "serviceLevel", label = "ServiceLevel" },
                new { key = "amount", label = "Amount" },
                new { key = "currencyCode", label = "CurrencyCode" },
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
            return Ok(_mapper.Map<ShippingRateQuoteDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ShippingRateQuoteDto dto)
        {
            var entity = _mapper.Map<ShippingRateQuote>(dto);
            entity.ShippingRateQuoteId = Guid.NewGuid();
            if (dto == null) return BadRequest();
            entity.IsActive = dto.IsActive;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ShippingRateQuoteId }, _mapper.Map<ShippingRateQuoteDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ShippingRateQuoteDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ShippingRateQuote>(dto);
            entity.ShippingRateQuoteId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ShippingRateQuoteDto>(updated));
        }
    }
}
