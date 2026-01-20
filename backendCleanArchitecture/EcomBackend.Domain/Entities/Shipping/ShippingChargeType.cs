using System;

namespace EcomBackend.Domain.Entities.Shipping
{
    public class ShippingChargeType
    {
        public Guid ShippingChargeTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
