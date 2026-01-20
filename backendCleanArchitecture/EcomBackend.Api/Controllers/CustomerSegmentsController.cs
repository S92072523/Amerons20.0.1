using AutoMapper;
using EcomBackend.Application.DTOs.Marketing;
using EcomBackend.Application.Interfaces.Marketing;
using EcomBackend.Domain.Entities.Marketing;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/customer-segments")]
    public class CustomerSegmentsController : ControllerBase
    {
        private readonly ICustomerSegmentsRepository _repo;
        private readonly IMapper _mapper;

        public CustomerSegmentsController(ICustomerSegmentsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<CustomerSegmentDto>>(items);

            var columns = new[]
            {
                new { key = "customerSegmentId", label = "CustomerSegmentId" },
                new { key = "code", label = "Code" },
                new { key = "name", label = "Name" },
                new { key = "description", label = "Description" },
                new { key = "isActive", label = "IsActive" },
                new { key = "memberCount", label = "MemberCount" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<CustomerSegmentDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CustomerSegmentDto dto)
        {
            var entity = _mapper.Map<CustomerSegment>(dto);
            entity.CustomerSegmentId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.CustomerSegmentId }, _mapper.Map<CustomerSegmentDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] CustomerSegmentDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<CustomerSegment>(dto);
            entity.CustomerSegmentId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<CustomerSegmentDto>(updated));
        }
    }
}
