using System;

namespace EcomBackend.Application.DTOs.Stores
{
    public class StoreHourDto
    {
        public Guid StoreLocationId { get; set; }
        public string StoreCode { get; set; } = null!;
        public string StoreName { get; set; } = null!;
        public int DayOfWeek { get; set; }
        public TimeSpan OpenTime { get; set; }
        public TimeSpan CloseTime { get; set; }
        public bool IsActive { get; set; }
    }
}
