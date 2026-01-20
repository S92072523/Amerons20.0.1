using System;

namespace EcomBackend.Application.DTOs.Sales
{
    public class OrderStatusHistoryDto
    {
        public Guid OrderId { get; set; }
        public int SequenceNumber { get; set; }
        public string Status { get; set; } = null!;
        public DateTime ChangedAt { get; set; }
        public Guid? ChangedByUserId { get; set; }
        public bool IsActive { get; set; }
    }
}
