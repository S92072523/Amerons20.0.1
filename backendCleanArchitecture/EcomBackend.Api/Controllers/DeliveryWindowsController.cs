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
    [Route("api/delivery-windows")]
    public class DeliveryWindowsController : ControllerBase
    {
        private readonly IDeliveryWindowsRepository _repo;
        private readonly IMapper _mapper;

        public DeliveryWindowsController(IDeliveryWindowsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<DeliveryWindowDto>>(items);

            var columns = new[]
            {
                new { key = "deliveryWindowId", label = "DeliveryWindowId" },
                new { key = "orderId", label = "OrderId" },
                new { key = "startAt", label = "StartAt" },
                new { key = "endAt", label = "EndAt" },
                new { key = "type", label = "Type" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<DeliveryWindowDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] DeliveryWindowDto dto)
        {
            var entity = _mapper.Map<DeliveryWindow>(dto);
            entity.DeliveryWindowId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.DeliveryWindowId }, _mapper.Map<DeliveryWindowDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] DeliveryWindowDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<DeliveryWindow>(dto);
            entity.DeliveryWindowId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<DeliveryWindowDto>(updated));
        }
    }
}
