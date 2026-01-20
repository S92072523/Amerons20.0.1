using AutoMapper;
using EcomBackend.Application.DTOs.Payments;
using EcomBackend.Application.Interfaces.Payments;
using EcomBackend.Domain.Entities.Payments;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/gift-cards")]
    public class GiftCardsController : ControllerBase
    {
        private readonly IGiftCardsRepository _repo;
        private readonly IMapper _mapper;

        public GiftCardsController(IGiftCardsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<GiftCardDto>>(items);

            var columns = new[]
            {
                new { key = "giftCardId", label = "GiftCardId" },
                new { key = "code", label = "Code" },
                new { key = "balance", label = "Balance" },
                new { key = "currencyCode", label = "CurrencyCode" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] GiftCardDto dto)
        {
            var entity = _mapper.Map<GiftCard>(dto);
            entity.GiftCardId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.GiftCardId }, _mapper.Map<GiftCardDto>(created));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<GiftCardDto>(entity));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] GiftCardDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<GiftCard>(dto);
            entity.GiftCardId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<GiftCardDto>(updated));
        }
    }
}
