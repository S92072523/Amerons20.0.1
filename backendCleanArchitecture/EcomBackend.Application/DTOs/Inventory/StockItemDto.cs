using System;

namespace EcomBackend.Application.DTOs.Inventory
{
    public class StockItemDto
    {
        public Guid WarehouseId { get; set; }
        public string WarehouseName { get; set; } = null!;
        public Guid ProductVariantId { get; set; }
        public string VariantSku { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public int OnHandQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int SafetyStockQuantity { get; set; }
        public bool IsActive { get; set; }
    }
}
