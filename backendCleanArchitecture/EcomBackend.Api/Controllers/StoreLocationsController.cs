using AutoMapper;
using EcomBackend.Application.DTOs.Stores;
using EcomBackend.Application.Interfaces.Stores;
using EcomBackend.Domain.Entities.Stores;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/store-locations")]
    public class StoreLocationsController : ControllerBase
    {
        private readonly IStoreLocationsRepository _repo;
        private readonly IMapper _mapper;

        public StoreLocationsController(IStoreLocationsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<StoreLocationDto>>(items);

            var columns = new[]
            {
                new { key = "storeLocationId", label = "StoreLocationId" },
                new { key = "code", label = "Code" },
                new { key = "name", label = "Name" },
                new { key = "warehouseId", label = "WarehouseId" },
                new { key = "warehouseCode", label = "WarehouseCode" },
                new { key = "warehouseName", label = "WarehouseName" },
                new { key = "addressId", label = "AddressId" },
                new { key = "addressLine1", label = "AddressLine1" },
                new { key = "addressLine2", label = "AddressLine2" },
                new { key = "city", label = "City" },
                new { key = "region", label = "Region" },
                new { key = "postalCode", label = "PostalCode" },
                new { key = "countryCode", label = "CountryCode" },
                new { key = "phoneE164", label = "PhoneE164" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<StoreLocationDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] StoreLocationDto dto)
        {
            var entity = _mapper.Map<StoreLocation>(dto);
            entity.StoreLocationId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.StoreLocationId }, _mapper.Map<StoreLocationDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] StoreLocationDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<StoreLocation>(dto);
            entity.StoreLocationId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<StoreLocationDto>(updated));
        }
    }
}
