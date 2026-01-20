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
    [Route("api/segment-members")]
    public class SegmentMembersController : ControllerBase
    {
        private readonly ISegmentMembersRepository _repo;
        private readonly IMapper _mapper;

        public SegmentMembersController(ISegmentMembersRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<SegmentMemberDto>>(items);

            var columns = new[]
            {
                new { key = "segmentMemberId", label = "SegmentMemberId" },
                new { key = "customerSegmentId", label = "CustomerSegmentId" },
                new { key = "segmentCode", label = "SegmentCode" },
                new { key = "segmentName", label = "SegmentName" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "email", label = "Email" },
                new { key = "firstName", label = "First Name" },
                new { key = "lastName", label = "Last Name" },
                new { key = "joinedAt", label = "JoinedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{customerSegmentId:guid}/{customerId:guid}")]
        public async Task<ActionResult> GetById(Guid customerSegmentId, Guid customerId)
        {
            var item = await _repo.GetByIdAsync(customerSegmentId, customerId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<SegmentMemberDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] SegmentMemberDto dto)
        {
            var entity = _mapper.Map<SegmentMember>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { segmentId = created.CustomerSegmentId, customerId = created.CustomerId }, _mapper.Map<SegmentMemberDto>(created));
        }

        [HttpPut("{customerSegmentId:guid}/{customerId:guid}")]
        public async Task<ActionResult> Update(Guid customerSegmentId, Guid customerId, [FromBody] SegmentMemberDto dto)
        {
            var existing = await _repo.GetByIdAsync(customerSegmentId, customerId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<SegmentMember>(dto);
            entity.CustomerSegmentId = customerSegmentId;
            entity.CustomerId = customerId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<SegmentMemberDto>(updated));
        }
    }
}
