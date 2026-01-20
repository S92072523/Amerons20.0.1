using AutoMapper;
using EcomBackend.Application.DTOs.Customers;
using EcomBackend.Application.Interfaces.Customers;
using EcomBackend.Domain.Entities.Customers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/customer-lists")]
    public class CustomerListsController : ControllerBase
    {
        private readonly ICustomerListsRepository _repo;
        private readonly IMapper _mapper;

        public CustomerListsController(ICustomerListsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<CustomerListDto>>(items);

            var columns = new[]
            {
                new { key = "listId", label = "ListId" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "customerName", label = "Customer" },
                new { key = "listType", label = "ListType" },
                new { key = "name", label = "Name" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<CustomerListDto>(item));
        }

        [HttpGet("customer/{customerId:guid}")]
        public async Task<ActionResult> GetByCustomerId(Guid customerId)
        {
            var items = await _repo.GetByCustomerIdAsync(customerId);
            return Ok(_mapper.Map<IEnumerable<CustomerListDto>>(items));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CustomerListDto dto)
        {
            if (dto.ListId == Guid.Empty)
            {
                dto.ListId = Guid.NewGuid();
            }

            if (dto.CreatedAt == default)
            {
                dto.CreatedAt = DateTime.UtcNow;
            }

            var entity = _mapper.Map<CustomerList>(dto);
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { listId = created.ListId }, _mapper.Map<CustomerListDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] CustomerListDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<CustomerList>(dto);
            entity.ListId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<CustomerListDto>(updated));
        }
    }
}
