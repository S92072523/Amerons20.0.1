using System;

namespace EcomBackend.Application.DTOs.Inventory
{
    public class LotStockItemDto
    {
        public Guid WarehouseId { get; set; }
        public string WarehouseName { get; set; } = null!;
        public Guid LotId { get; set; }
        public string LotNumber { get; set; } = null!;
        public Guid ProductVariantId { get; set; }
        public string VariantSku { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public int OnHandQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public bool IsActive { get; set; }
    }
}
