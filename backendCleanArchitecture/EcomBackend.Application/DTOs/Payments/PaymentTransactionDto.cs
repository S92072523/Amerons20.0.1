using System;

namespace EcomBackend.Application.DTOs.Payments
{
    public class PaymentTransactionDto
    {
        public Guid PaymentTransactionId { get; set; }
        public Guid OrderId { get; set; }
        public string Method { get; set; } = null!;
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string? ProcessorReference { get; set; }
        public DateTime OccurredAt { get; set; }
        public string OrderNumber { get; set; } = null!;
        public string? CustomerEmail { get; set; }
        public string? CustomerName { get; set; }
        public bool IsActive { get; set; }
    }
}
