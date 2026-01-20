using System;

namespace EcomBackend.Domain.Entities.Shipping
{
    public class DeliveryWindow
    {
        public Guid DeliveryWindowId { get; set; }
        public Guid OrderId { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public string Type { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
}
