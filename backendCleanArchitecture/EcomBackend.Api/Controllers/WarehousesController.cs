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
    [Route("api/warehouses")]
    public class WarehousesController : ControllerBase
    {
        private readonly IWarehousesRepository _repo;
        private readonly IMapper _mapper;

        public WarehousesController(IWarehousesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<WarehouseDto>>(items);

            var columns = new[]
            {
                new { key = "warehouseId", label = "WarehouseId" },
                new { key = "code", label = "Code" },
                new { key = "name", label = "Name" },
                new { key = "countryCode", label = "CountryCode" },
                new { key = "isStore", label = "IsStore" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<WarehouseDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] WarehouseDto dto)
        {
            var entity = _mapper.Map<Warehouse>(dto);
            entity.WarehouseId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.WarehouseId }, _mapper.Map<WarehouseDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] WarehouseDto dto)
        {
            var entity = _mapper.Map<Warehouse>(dto);
            entity.WarehouseId = id;
            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return NotFound();
            return Ok(_mapper.Map<WarehouseDto>(updated));
        }
    }
}
