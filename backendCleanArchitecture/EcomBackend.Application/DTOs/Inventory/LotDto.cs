using System;

namespace EcomBackend.Application.DTOs.Inventory
{
    public class LotDto
    {
        public Guid LotId { get; set; }
        public Guid ProductVariantId { get; set; }
        public string? VariantSku { get; set; }
        public string? ProductName { get; set; }
        public string LotNumber { get; set; } = null!;
        public DateTime? ManufactureDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? Notes { get; set; }
    }
}
