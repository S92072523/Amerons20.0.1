using System;

namespace EcomBackend.Application.DTOs.Analytics
{
    public class DailyKpiSnapshotDto
    {
        public string DailyKpiSnapshotId { get; set; } = null!;
        public DateTime SnapshotDate { get; set; }
        public string? Channel { get; set; }
        public string? CountryCode { get; set; }
        public int SessionsCount { get; set; }
        public int VisitorsCount { get; set; }
        public int OrdersCount { get; set; }
        public decimal RevenueAmount { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public int NewCustomersCount { get; set; }
        public bool IsActive { get; set; }
    }
}
