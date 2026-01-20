using System;

namespace EcomBackend.Application.DTOs.Stores
{
    public class StoreLocationDto
    {
        public Guid StoreLocationId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public Guid WarehouseId { get; set; }
        public string WarehouseCode { get; set; } = null!;
        public string WarehouseName { get; set; } = null!;
        public Guid? AddressId { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? PostalCode { get; set; }
        public string? CountryCode { get; set; }
        public string? PhoneE164 { get; set; }
        public bool IsActive { get; set; }
    }
}
