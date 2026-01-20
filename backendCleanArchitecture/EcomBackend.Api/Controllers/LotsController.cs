using AutoMapper;
using EcomBackend.Application.DTOs.Inventory;
using EcomBackend.Application.Interfaces.Inventory;
using EcomBackend.Domain.Entities.Inventory;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/lots")]
    public class LotsController : ControllerBase
    {
        private readonly ILotsRepository _repo;
        private readonly IMapper _mapper;

        public LotsController(ILotsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<LotDto>>(items);

            var columns = new[]
            {
                new { key = "lotId", label = "LotId" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "productName", label = "ProductName" },
                new { key = "lotNumber", label = "LotNumber" },
                new { key = "manufactureDate", label = "ManufactureDate" },
                new { key = "expirationDate", label = "ExpirationDate" },
                new { key = "notes", label = "Notes" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<LotDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] LotDto dto)
        {
            var entity = _mapper.Map<Lot>(dto);
            entity.LotId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.LotId }, _mapper.Map<LotDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] LotDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<Lot>(dto);
            entity.LotId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<LotDto>(updated));
        }
    }
}
