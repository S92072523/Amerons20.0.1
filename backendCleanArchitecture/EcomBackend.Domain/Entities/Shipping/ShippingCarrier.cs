using System;

namespace EcomBackend.Domain.Entities.Shipping
{
    public class ShippingCarrier
    {
        public Guid ShippingCarrierId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
