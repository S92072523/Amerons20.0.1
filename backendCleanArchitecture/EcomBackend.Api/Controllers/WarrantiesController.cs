using AutoMapper;
using EcomBackend.Application.DTOs.Returns;
using EcomBackend.Application.Interfaces.Returns;
using EcomBackend.Domain.Entities.Returns;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/warranties")]
    public class WarrantiesController : ControllerBase
    {
        private readonly IWarrantiesRepository _repo;
        private readonly IMapper _mapper;

        public WarrantiesController(IWarrantiesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<WarrantyDto>>(items);

            var columns = new[]
            {
                new { key = "warrantyId", label = "WarrantyId" },
                new { key = "orderId", label = "OrderId" },
                new { key = "orderNumber", label = "OrderNumber" },
                new { key = "customerEmail", label = "CustomerEmail" },
                new { key = "customerName", label = "CustomerName" },
                new { key = "isActive", label = "IsActive" },
                new { key = "orderLineNumber", label = "OrderLineNumber" },
                new { key = "termMonths", label = "TermMonths" },
                new { key = "startedAt", label = "StartedAt" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<WarrantyDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] WarrantyDto dto)
        {
            var entity = _mapper.Map<Warranty>(dto);
            entity.WarrantyId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.WarrantyId }, _mapper.Map<WarrantyDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] WarrantyDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<Warranty>(dto);
            entity.WarrantyId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<WarrantyDto>(updated));
        }
    }
}
