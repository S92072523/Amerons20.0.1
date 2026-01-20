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
    [Route("api/order-items")]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemsRepository _repo;
        private readonly IMapper _mapper;

        public OrderItemsController(IOrderItemsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<OrderItemDto>>(items);

            var columns = new[]
            {
                new { key = "orderId", label = "OrderId" },
                new { key = "lineNumber", label = "LineNumber" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "quantity", label = "Quantity" },
                new { key = "unitPrice", label = "UnitPrice" },
                new { key = "lineDiscount", label = "LineDiscount" },
                new { key = "lineTotal", label = "LineTotal" },
                new { key = "notes", label = "Notes" },
                new { key = "isActive", label = "IsActive" }
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{orderId:guid}/{lineNumber:int}")]
        public async Task<ActionResult> GetById(Guid orderId, int lineNumber)
        {
            var item = await _repo.GetByIdAsync(orderId, lineNumber);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<OrderItemDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] OrderItemDto dto)
        {
            var entity = _mapper.Map<OrderItem>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.OrderId }, _mapper.Map<OrderItemDto>(created));
        }

        [HttpPut("{orderId:guid}/{lineNumber:int}")]
        public async Task<ActionResult> Update(Guid orderId, int lineNumber, [FromBody] OrderItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(orderId, lineNumber);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<OrderItem>(dto);
            entity.OrderId = orderId;
            entity.LineNumber = lineNumber;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<OrderItemDto>(updated));
        }
    }
}
