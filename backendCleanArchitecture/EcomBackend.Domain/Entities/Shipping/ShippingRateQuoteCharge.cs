using System;

namespace EcomBackend.Domain.Entities.Shipping
{
    public class ShippingRateQuoteCharge
    {
        public Guid ShippingRateQuoteChargeId { get; set; }
        public Guid ShippingRateQuoteId { get; set; }
        public Guid ShippingChargeTypeId { get; set; }
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
