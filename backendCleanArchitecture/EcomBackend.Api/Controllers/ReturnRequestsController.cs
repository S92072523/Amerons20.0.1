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
    [Route("api/return-requests")]
    public class ReturnRequestsController : ControllerBase
    {
        private readonly IReturnRequestsRepository _repo;
        private readonly IMapper _mapper;

        public ReturnRequestsController(IReturnRequestsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ReturnRequestDto>>(items);

            var columns = new[]
            {
                new { key = "returnRequestId", label = "ReturnRequestId" },
                new { key = "orderId", label = "OrderId" },
                new { key = "orderNumber", label = "OrderNumber" },
                new { key = "reasonCode", label = "ReasonCode" },
                new { key = "status", label = "Status" },
                new { key = "isActive", label = "IsActive" },
                new { key = "createdAt", label = "CreatedAt" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ReturnRequestDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ReturnRequestDto dto)
        {
            var entity = _mapper.Map<ReturnRequest>(dto);
            entity.ReturnRequestId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ReturnRequestId }, _mapper.Map<ReturnRequestDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ReturnRequestDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ReturnRequest>(dto);
            entity.ReturnRequestId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ReturnRequestDto>(updated));
        }
    }
}
