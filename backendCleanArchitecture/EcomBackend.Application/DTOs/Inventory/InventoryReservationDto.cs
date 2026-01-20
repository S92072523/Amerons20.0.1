using System;

namespace EcomBackend.Application.DTOs.Inventory
{
    public class InventoryReservationDto
    {
        public Guid InventoryReservationId { get; set; }
        public Guid WarehouseId { get; set; }
        public string WarehouseName { get; set; } = null!;
        public Guid ProductVariantId { get; set; }
        public string VariantSku { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public Guid? OrderId { get; set; }
        public int Quantity { get; set; }
        public string Purpose { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public bool IsActive { get; set; }
    }
}
