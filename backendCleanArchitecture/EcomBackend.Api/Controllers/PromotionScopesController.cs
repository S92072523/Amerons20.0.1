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
    [Route("api/promotion-scopes")]
    public class PromotionScopesController : ControllerBase
    {
        private readonly IPromotionScopesRepository _repo;
        private readonly IMapper _mapper;

        public PromotionScopesController(IPromotionScopesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<PromotionScopeDto>>(items);

            var columns = new[]
            {
                new { key = "promotionScopeId", label = "PromotionScopeId" },
                new { key = "promotionId", label = "PromotionId" },
                new { key = "promotionCode", label = "PromotionCode" },
                new { key = "promotionName", label = "PromotionName" },
                new { key = "scopeType", label = "ScopeType" },
                new { key = "scopeReferenceId", label = "ScopeReferenceId" },
                new { key = "scopeReferenceName", label = "ScopeReferenceName" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<PromotionScopeDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] PromotionScopeDto dto)
        {
            var entity = _mapper.Map<PromotionScope>(dto);
            entity.PromotionScopeId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.PromotionScopeId }, _mapper.Map<PromotionScopeDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] PromotionScopeDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<PromotionScope>(dto);
            entity.PromotionScopeId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<PromotionScopeDto>(updated));
        }
    }
}
