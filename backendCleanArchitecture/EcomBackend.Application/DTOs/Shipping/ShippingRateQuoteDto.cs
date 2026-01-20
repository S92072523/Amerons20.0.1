using System;

namespace EcomBackend.Application.DTOs.Shipping
{
    public class ShippingRateQuoteDto
    {
        public Guid ShippingRateQuoteId { get; set; }
        public Guid OrderId { get; set; }
        public Guid ShippingCarrierId { get; set; }
        public string ServiceLevel { get; set; } = null!;
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public bool IsActive { get; set; }
        // Display fields from JOINs
        public string? OrderNumber { get; set; }
        public string? CarrierName { get; set; }
    }
}
