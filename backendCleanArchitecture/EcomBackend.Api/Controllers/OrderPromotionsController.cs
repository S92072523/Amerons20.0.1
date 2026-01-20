using AutoMapper;
using EcomBackend.Application.DTOs.Sales;
using EcomBackend.Application.Interfaces.Sales;
using EcomBackend.Domain.Entities.Sales;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/order-promotions")]
    public class OrderPromotionsController : ControllerBase
    {
        private readonly IOrderPromotionsRepository _repo;
        private readonly IMapper _mapper;

        public OrderPromotionsController(IOrderPromotionsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<OrderPromotionDto>>(items);

            var columns = new[]
            {
                new { key = "orderId", label = "OrderId" },
                new { key = "promotionId", label = "PromotionId" },
                new { key = "code", label = "Code" },
                new { key = "discountAmount", label = "DiscountAmount" },
                new { key = "isActive", label = "IsActive" }
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{orderId:guid}/{promotionId:guid}")]
        public async Task<ActionResult> GetById(Guid orderId, Guid promotionId)
        {
            var item = await _repo.GetByIdAsync(orderId, promotionId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<OrderPromotionDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] OrderPromotionDto dto)
        {
            var entity = _mapper.Map<OrderPromotion>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.OrderId }, _mapper.Map<OrderPromotionDto>(created));
        }

        [HttpPut("{orderId:guid}/{promotionId:guid}")]
        public async Task<ActionResult> Update(Guid orderId, Guid promotionId, [FromBody] OrderPromotionDto dto)
        {
            var existing = await _repo.GetByIdAsync(orderId, promotionId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<OrderPromotion>(dto);
            entity.OrderId = orderId;
            entity.PromotionId = promotionId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<OrderPromotionDto>(updated));
        }
    }
}
