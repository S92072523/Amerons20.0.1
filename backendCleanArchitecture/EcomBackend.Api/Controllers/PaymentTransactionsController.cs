using AutoMapper;
using EcomBackend.Application.DTOs.Payments;
using EcomBackend.Application.Interfaces.Payments;
using EcomBackend.Domain.Entities.Payments;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/payment-transactions")]
    public class PaymentTransactionsController : ControllerBase
    {
        private readonly IPaymentTransactionsRepository _repo;
        private readonly IMapper _mapper;

        public PaymentTransactionsController(IPaymentTransactionsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<PaymentTransactionDto>>(items);

            var columns = new[]
            {
                new { key = "paymentTransactionId", label = "PaymentTransactionId" },
                new { key = "orderId", label = "OrderId" },
                new { key = "orderNumber", label = "OrderNumber" },
                new { key = "customerEmail", label = "CustomerEmail" },
                new { key = "customerName", label = "CustomerName" },
                new { key = "method", label = "Method" },
                new { key = "amount", label = "Amount" },
                new { key = "currencyCode", label = "CurrencyCode" },
                new { key = "status", label = "Status" },
                new { key = "processorReference", label = "ProcessorReference" },
                new { key = "occurredAt", label = "OccurredAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] PaymentTransactionDto dto)
        {
            var entity = _mapper.Map<PaymentTransaction>(dto);
            entity.PaymentTransactionId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.PaymentTransactionId }, _mapper.Map<PaymentTransactionDto>(created));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<PaymentTransactionDto>(entity));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] PaymentTransactionDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            var entity = _mapper.Map<PaymentTransaction>(dto);
            entity.PaymentTransactionId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<PaymentTransactionDto>(updated));
        }
    }
}
