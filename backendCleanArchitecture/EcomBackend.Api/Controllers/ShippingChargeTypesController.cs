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
    [Route("api/shipping-charge-types")]
    public class ShippingChargeTypesController : ControllerBase
    {
        private readonly IShippingChargeTypesRepository _repo;
        private readonly IMapper _mapper;

        public ShippingChargeTypesController(IShippingChargeTypesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ShippingChargeTypeDto>>(items);

            var columns = new[]
            {
                new { key = "shippingChargeTypeId", label = "ShippingChargeTypeId" },
                new { key = "code", label = "Code" },
                new { key = "name", label = "Name" },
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
            return Ok(_mapper.Map<ShippingChargeTypeDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ShippingChargeTypeDto dto)
        {
            var entity = _mapper.Map<ShippingChargeType>(dto);
            entity.ShippingChargeTypeId = Guid.NewGuid();
            if (dto == null) return BadRequest();
            entity.IsActive = dto.IsActive;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ShippingChargeTypeId }, _mapper.Map<ShippingChargeTypeDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ShippingChargeTypeDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ShippingChargeType>(dto);
            entity.ShippingChargeTypeId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ShippingChargeTypeDto>(updated));
        }
    }
}
