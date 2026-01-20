using System;

namespace EcomBackend.Application.DTOs.Shipping
{
    public class ShipmentItemLotDto
    {
        public string? ShipmentItemLotId { get; set; }
        public Guid ShipmentId { get; set; }
        public Guid OrderId { get; set; }
        public int OrderLineNumber { get; set; }
        public Guid LotId { get; set; }
        public int Quantity { get; set; }
        public bool IsActive { get; set; }
        // Display fields from JOINs - not required for create
        public string? ShipmentNumber { get; set; }
        public string? LotNumber { get; set; }
        public Guid? ProductVariantId { get; set; }
        public string? VariantSku { get; set; }
        public string? ProductName { get; set; }
    }
}
