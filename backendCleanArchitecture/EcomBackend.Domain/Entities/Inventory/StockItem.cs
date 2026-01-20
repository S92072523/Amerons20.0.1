using System;

namespace EcomBackend.Domain.Entities.Inventory
{
    public class StockItem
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
