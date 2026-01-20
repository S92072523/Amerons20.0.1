using System;

namespace EcomBackend.Domain.Entities.Shipping
{
    public class ShipmentCharge
    {
        public Guid ShipmentChargeId { get; set; }
        public Guid ShipmentId { get; set; }
        public Guid ShippingChargeTypeId { get; set; }
        public decimal Amount { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsCustomerCharge { get; set; }
        public bool IsActive { get; set; }
        // Display fields from JOINs
        public string? ShipmentNumber { get; set; }
        public string? ChargeTypeCode { get; set; }
        public string? ChargeTypeName { get; set; }
    }
}
