using System;

namespace EcomBackend.Application.DTOs.Inventory
{
    public class WarehouseDto
    {
        public Guid WarehouseId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string CountryCode { get; set; } = null!;
        public bool IsStore { get; set; }
        public bool IsActive { get; set; }
    }
}
