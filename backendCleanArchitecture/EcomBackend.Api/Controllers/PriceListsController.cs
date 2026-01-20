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
    [Route("api/price-lists")]
    public class PriceListsController : ControllerBase
    {
        private readonly IPriceListsRepository _repo;
        private readonly IMapper _mapper;

        public PriceListsController(IPriceListsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<PriceListDto>>(items);

            var columns = new[]
            {
                new { key = "priceListId", label = "PriceListId" },
                new { key = "name", label = "Name" },
                new { key = "currencyCode", label = "CurrencyCode" },
                new { key = "countryCode", label = "CountryCode" },
                new { key = "channel", label = "Channel" },
                new { key = "validFrom", label = "ValidFrom" },
                new { key = "validTo", label = "ValidTo" },
                new { key = "isDefault", label = "IsDefault" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(System.Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<PriceListDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] PriceListDto dto)
        {
            var entity = _mapper.Map<PriceList>(dto);
            entity.PriceListId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.PriceListId }, _mapper.Map<PriceListDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] PriceListDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<PriceList>(dto);
            entity.PriceListId = id;

            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return NotFound();

            return Ok(_mapper.Map<PriceListDto>(updated));
        }
    }
}
