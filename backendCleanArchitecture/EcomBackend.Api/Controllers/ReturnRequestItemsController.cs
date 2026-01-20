using AutoMapper;
using EcomBackend.Application.DTOs.Returns;
using EcomBackend.Application.Interfaces.Returns;
using EcomBackend.Domain.Entities.Returns;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/return-request-items")]
    public class ReturnRequestItemsController : ControllerBase
    {
        private readonly IReturnRequestItemsRepository _repo;
        private readonly IMapper _mapper;

        public ReturnRequestItemsController(IReturnRequestItemsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ReturnRequestItemDto>>(items);

            var columns = new[]
            {
                new { key = "returnRequestId", label = "ReturnRequestId" },
                new { key = "orderId", label = "OrderId" },
                new { key = "orderLineNumber", label = "OrderLineNumber" },
                new { key = "quantity", label = "Quantity" },
                new { key = "action", label = "Action" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{returnRequestId:guid}/{orderId:guid}/{orderLineNumber:int}")]
        public async Task<ActionResult> GetById(Guid returnRequestId, Guid orderId, int orderLineNumber)
        {
            var item = await _repo.GetByIdAsync(returnRequestId, orderId, orderLineNumber);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ReturnRequestItemDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ReturnRequestItemDto dto)
        {
            var entity = _mapper.Map<ReturnRequestItem>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ReturnRequestId }, _mapper.Map<ReturnRequestItemDto>(created));
        }

        [HttpPut("{returnRequestId:guid}/{orderId:guid}/{orderLineNumber:int}")]
        public async Task<ActionResult> Update(Guid returnRequestId, Guid orderId, int orderLineNumber, [FromBody] ReturnRequestItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(returnRequestId, orderId, orderLineNumber);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ReturnRequestItem>(dto);
            entity.ReturnRequestId = returnRequestId;
            entity.OrderId = orderId;
            entity.OrderLineNumber = orderLineNumber;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ReturnRequestItemDto>(updated));
        }
    }
}
