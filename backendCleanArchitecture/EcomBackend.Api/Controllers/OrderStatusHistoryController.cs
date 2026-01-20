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
    [Route("api/order-status-history")]
    public class OrderStatusHistoryController : ControllerBase
    {
        private readonly IOrderStatusHistoryRepository _repo;
        private readonly IMapper _mapper;

        public OrderStatusHistoryController(IOrderStatusHistoryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<OrderStatusHistoryDto>>(items);

            var columns = new[]
            {
                new { key = "orderId", label = "OrderId" },
                new { key = "sequenceNumber", label = "SequenceNumber" },
                new { key = "status", label = "Status" },
                new { key = "changedAt", label = "ChangedAt" },
                new { key = "changedByUserId", label = "ChangedByUserId" },
                new { key = "isActive", label = "IsActive" }
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{orderId:guid}/{sequenceNumber:int}")]
        public async Task<ActionResult> GetById(Guid orderId, int sequenceNumber)
        {
            var item = await _repo.GetByIdAsync(orderId, sequenceNumber);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<OrderStatusHistoryDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] OrderStatusHistoryDto dto)
        {
            var entity = _mapper.Map<OrderStatusHistory>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.OrderId }, _mapper.Map<OrderStatusHistoryDto>(created));
        }

        [HttpPut("{orderId:guid}/{sequenceNumber:int}")]
        public async Task<ActionResult> Update(Guid orderId, int sequenceNumber, [FromBody] OrderStatusHistoryDto dto)
        {
            var existing = await _repo.GetByIdAsync(orderId, sequenceNumber);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<OrderStatusHistory>(dto);
            entity.OrderId = orderId;
            entity.SequenceNumber = sequenceNumber;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<OrderStatusHistoryDto>(updated));
        }
    }
}
