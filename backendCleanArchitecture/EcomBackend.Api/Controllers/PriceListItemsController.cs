using AutoMapper;
using EcomBackend.Application.DTOs.Pricing;
using EcomBackend.Application.Interfaces.Pricing;
using EcomBackend.Domain.Entities.Pricing;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/price-list-items")]
    public class PriceListItemsController : ControllerBase
    {
        private readonly IPriceListItemsRepository _repo;
        private readonly IMapper _mapper;

        public PriceListItemsController(IPriceListItemsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<PriceListItemDto>>(items);

            var columns = new[]
            {
                new { key = "priceListId", label = "PriceListId" },
                new { key = "priceListName", label = "PriceListName" },
                new { key = "currencyCode", label = "CurrencyCode" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "productName", label = "ProductName" },
                new { key = "unitPrice", label = "UnitPrice" },
                new { key = "compareAtPrice", label = "CompareAtPrice" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{priceListId:guid}/{productVariantId:guid}")]
        public async Task<ActionResult> GetById(Guid priceListId, Guid productVariantId)
        {
            var item = await _repo.GetByIdAsync(priceListId, productVariantId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<PriceListItemDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] PriceListItemDto dto)
        {
            var entity = _mapper.Map<PriceListItem>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { priceListId = created.PriceListId, variantId = created.ProductVariantId }, _mapper.Map<PriceListItemDto>(created));
        }

        [HttpPut("{priceListId:guid}/{productVariantId:guid}")]
        public async Task<ActionResult> Update(Guid priceListId, Guid productVariantId, [FromBody] PriceListItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(priceListId, productVariantId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<PriceListItem>(dto);
            entity.PriceListId = priceListId;
            entity.ProductVariantId = productVariantId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<PriceListItemDto>(updated));
        }
    }
}
