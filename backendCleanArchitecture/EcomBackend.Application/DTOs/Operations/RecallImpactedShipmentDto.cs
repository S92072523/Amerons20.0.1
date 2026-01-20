using System;

namespace EcomBackend.Application.DTOs.Operations
{
    public class RecallImpactedShipmentDto
    {
        public Guid ProductRecallId { get; set; }
        public string RecallCode { get; set; } = null!;
        public Guid ShipmentId { get; set; }
        public string ShipmentNumber { get; set; } = null!;
        public Guid OrderId { get; set; }
        public int OrderLineNumber { get; set; }
        public Guid LotId { get; set; }
        public string LotNumber { get; set; } = null!;
        public Guid ProductVariantId { get; set; }
        public string VariantSku { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public int Quantity { get; set; }
        public bool IsActive { get; set; }
    }
}
