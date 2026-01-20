using System;

namespace EcomBackend.Domain.Entities.Operations
{
    public class DocumentLink
    {
        public Guid DocumentLinkId { get; set; }
        public string OwnerType { get; set; } = null!;
        public Guid OwnerId { get; set; }
        public string Kind { get; set; } = null!;
        public string Url { get; set; } = null!;
        public bool IsActive { get; set; }
        public Guid? ShipmentId { get; set; }
        public string? ShipmentTrackingNumber { get; set; }
        public string? ShipmentStatus { get; set; }
        public string? ShippingCarrierName { get; set; }
        public string? OrderNumber { get; set; }
        public DateTime? ShipmentCreatedAt { get; set; }
    }
}
