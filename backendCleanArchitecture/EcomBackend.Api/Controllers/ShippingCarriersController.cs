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
    [Route("api/shipping-carriers")]
    public class ShippingCarriersController : ControllerBase
    {
        private readonly IShippingCarriersRepository _repo;
        private readonly IMapper _mapper;

        public ShippingCarriersController(IShippingCarriersRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ShippingCarrierDto>>(items);

            var columns = new[]
            {
                new { key = "shippingCarrierId", label = "ShippingCarrierId" },
                new { key = "code", label = "Code" },
                new { key = "name", label = "Name" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ShippingCarrierDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ShippingCarrierDto dto)
        {
            var entity = _mapper.Map<ShippingCarrier>(dto);
            entity.ShippingCarrierId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ShippingCarrierId }, _mapper.Map<ShippingCarrierDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ShippingCarrierDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ShippingCarrier>(dto);
            entity.ShippingCarrierId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ShippingCarrierDto>(updated));
        }
    }
}
