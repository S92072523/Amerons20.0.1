using System;

namespace EcomBackend.Application.DTOs.Shipping
{
    public class ShippingChargeTypeDto
    {
        public Guid ShippingChargeTypeId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
