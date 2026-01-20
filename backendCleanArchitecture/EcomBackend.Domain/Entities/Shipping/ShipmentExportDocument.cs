using System;

namespace EcomBackend.Domain.Entities.Shipping
{
    public class ShipmentExportDocument
    {
        public Guid ShipmentExportDocumentId { get; set; }
        public Guid ShipmentId { get; set; }
        public string DocumentType { get; set; } = null!;
        public string DocumentUrl { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        // Display field from JOIN
        public string? ShipmentNumber { get; set; }
    }
}
