using System;

namespace EcomBackend.Application.DTOs.Shipping
{
    public class ShippingCarrierDto
    {
        public Guid ShippingCarrierId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
