using System;

namespace EcomBackend.Domain.Entities.Shipping
{
    public class Shipment
    {
        public Guid ShipmentId { get; set; }
        public Guid OrderId { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid ShippingCarrierId { get; set; }
        public string ServiceLevel { get; set; } = null!;
        public string? TrackingNumber { get; set; }
        public string Status { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public string Incoterm { get; set; } = null!;
        public decimal? DeclaredValue { get; set; }
        public string? DeclaredCurrencyCode { get; set; }
        public string TransportMode { get; set; } = null!;
        public string? PortOfLoadingCode { get; set; }
        public string? PortOfLoadingName { get; set; }
        public string? PortOfDischargeCode { get; set; }
        public string? PortOfDischargeName { get; set; }
        public string? OrderNumber { get; set; }
        public string? WarehouseName { get; set; }
        public string? ShippingCarrierName { get; set; }
    }
}
