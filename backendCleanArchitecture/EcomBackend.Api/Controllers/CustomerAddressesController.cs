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
    [Route("api/customer-addresses")]
    public class CustomerAddressesController : ControllerBase
    {
        private readonly ICustomerAddressesRepository _repo;
        private readonly IMapper _mapper;

        public CustomerAddressesController(ICustomerAddressesRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<CustomerAddressDto>>(items);

            var columns = new[]
            {
                new { key = "addressId", label = "AddressId" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "customerName", label = "CustomerName" },
                new { key = "line1", label = "Line1" },
                new { key = "line2", label = "Line2" },
                new { key = "city", label = "City" },
                new { key = "region", label = "Region" },
                new { key = "postalCode", label = "PostalCode" },
                new { key = "countryCode", label = "CountryCode" },
                new { key = "isBusiness", label = "IsBusiness" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<CustomerAddressDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CustomerAddressDto dto)
        {
            var entity = _mapper.Map<CustomerAddress>(dto);
            entity.AddressId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.AddressId }, _mapper.Map<CustomerAddressDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] CustomerAddressDto dto)
        {
            var entity = _mapper.Map<CustomerAddress>(dto);
            entity.AddressId = id;
            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return NotFound();
            return Ok(_mapper.Map<CustomerAddressDto>(updated));
        }
    }
}
