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
    [Route("api/store-hours")]
    public class StoreHoursController : ControllerBase
    {
        private readonly IStoreHoursRepository _repo;
        private readonly IMapper _mapper;

        public StoreHoursController(IStoreHoursRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<StoreHourDto>>(items);

            var columns = new[]
            {
                new { key = "storeLocationId", label = "StoreLocationId" },
                new { key = "storeCode", label = "StoreCode" },
                new { key = "storeName", label = "StoreName" },
                new { key = "dayOfWeek", label = "DayOfWeek" },
                new { key = "openTime", label = "OpenTime" },
                new { key = "closeTime", label = "CloseTime" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{storeLocationId:guid}/{dayOfWeek:int}")]
        public async Task<ActionResult> GetById(Guid storeLocationId, int dayOfWeek)
        {
            var item = await _repo.GetByIdAsync(storeLocationId, dayOfWeek);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<StoreHourDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] StoreHourDto dto)
        {
            var entity = _mapper.Map<StoreHour>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { storeLocationId = created.StoreLocationId, dayOfWeek = created.DayOfWeek }, _mapper.Map<StoreHourDto>(created));
        }

        [HttpPut("{storeLocationId:guid}/{dayOfWeek:int}")]
        public async Task<ActionResult> Update(Guid storeLocationId, int dayOfWeek, [FromBody] StoreHourDto dto)
        {
            var existing = await _repo.GetByIdAsync(storeLocationId, dayOfWeek);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<StoreHour>(dto);
            entity.StoreLocationId = storeLocationId;
            entity.DayOfWeek = dayOfWeek;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<StoreHourDto>(updated));
        }
    }
}
