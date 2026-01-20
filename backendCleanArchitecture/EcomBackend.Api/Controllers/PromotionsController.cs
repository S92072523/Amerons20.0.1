using AutoMapper;
using EcomBackend.Application.DTOs.Pricing;
using EcomBackend.Application.Interfaces.Pricing;
using EcomBackend.Domain.Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/promotions")]
    public class PromotionsController : ControllerBase
    {
        private readonly IPromotionsRepository _repo;
        private readonly IMapper _mapper;

        public PromotionsController(IPromotionsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<PromotionDto>>(items);

            var columns = new[]
            {
                new { key = "promotionId", label = "PromotionId" },
                new { key = "code", label = "Code" },
                new { key = "name", label = "Name" },
                new { key = "promotionType", label = "PromotionType" },
                new { key = "value", label = "Value" },
                new { key = "startsAt", label = "StartsAt" },
                new { key = "endsAt", label = "EndsAt" },
                new { key = "stackable", label = "Stackable" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] PromotionDto dto)
        {
            var entity = _mapper.Map<Promotion>(dto);
            entity.PromotionId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.PromotionId }, _mapper.Map<PromotionDto>(created));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<PromotionDto>(entity));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] PromotionDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<Promotion>(dto);
            entity.PromotionId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<PromotionDto>(updated));
        }
    }
}
