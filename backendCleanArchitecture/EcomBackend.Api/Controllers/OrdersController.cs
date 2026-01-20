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
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersRepository _repo;
        private readonly IMapper _mapper;

        public OrdersController(IOrdersRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public class LookupRequest
        {
            public string Email { get; set; } = null!;
            public string PostalCode { get; set; } = null!;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<OrderDto>>(items);

            var columns = new[]
            {
                new { key = "orderId", label = "OrderId" },
                new { key = "orderNumber", label = "OrderNumber" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "billingAddressId", label = "BillingAddressId" },
                new { key = "shippingAddressId", label = "ShippingAddressId" },
                new { key = "currencyCode", label = "CurrencyCode" },
                new { key = "subtotalAmount", label = "SubtotalAmount" },
                new { key = "shippingAmount", label = "ShippingAmount" },
                new { key = "taxAmount", label = "TaxAmount" },
                new { key = "discountAmount", label = "DiscountAmount" },
                new { key = "isActive", label = "IsActive" },
                new { key = "totalAmount", label = "TotalAmount" },
                new { key = "channel", label = "Channel" },
                new { key = "fulfillmentType", label = "FulfillmentType" },
                new { key = "status", label = "Status" },
                new { key = "placedAt", label = "PlacedAt" },
                new { key = "updatedAt", label = "UpdatedAt" },
                new { key = "customerEmail", label = "CustomerEmail" },
                new { key = "customerName", label = "CustomerName" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<OrderDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] OrderDto dto)
        {
            var entity = _mapper.Map<Order>(dto);
            entity.OrderId = Guid.NewGuid();
            entity.PlacedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.OrderId }, _mapper.Map<OrderDto>(created));
        }

        [HttpPost("lookup")]
        public async Task<ActionResult> Lookup([FromBody] LookupRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.PostalCode))
                return BadRequest(new { message = "Email and PostalCode are required" });

            var items = await _repo.FindByEmailAndPostalAsync(req.Email.Trim(), req.PostalCode.Trim());
            var rows = _mapper.Map<IEnumerable<OrderDto>>(items);
            return Ok(rows);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] OrderDto dto)
        {
            var entity = _mapper.Map<Order>(dto);
            entity.OrderId = id;
            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return NotFound();
            return Ok(_mapper.Map<OrderDto>(updated));
        }
    }
}
