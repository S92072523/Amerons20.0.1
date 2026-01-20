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
    [Route("api/customer-subscriptions")]
    public class SubscriptionsController : ControllerBase
    {
        private readonly ISubscriptionsRepository _repo;
        private readonly IMapper _mapper;

        public SubscriptionsController(ISubscriptionsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<SubscriptionDto>>(items);

            var columns = new[]
            {
                new { key = "subscriptionId", label = "SubscriptionId" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "email", label = "Email" },
                new { key = "firstName", label = "First Name" },
                new { key = "lastName", label = "Last Name" },
                new { key = "phoneE164", label = "PhoneE164" },
                new { key = "channel", label = "Channel" },
                new { key = "status", label = "Status" },
                new { key = "updatedAt", label = "UpdatedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<SubscriptionDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] SubscriptionDto dto)
        {
            var entity = _mapper.Map<Subscription>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { customerId = created.CustomerId, channel = created.Channel }, _mapper.Map<SubscriptionDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] SubscriptionDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<Subscription>(dto);
            entity.SubscriptionId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<SubscriptionDto>(updated));
        }
    }
}
