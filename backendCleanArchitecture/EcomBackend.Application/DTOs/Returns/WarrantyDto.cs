using System;

namespace EcomBackend.Application.DTOs.Returns
{
    public class WarrantyDto
    {
        public Guid WarrantyId { get; set; }
        public Guid OrderId { get; set; }
        public bool IsActive { get; set; }
        public int OrderLineNumber { get; set; }
        public int TermMonths { get; set; }
        public DateTime StartedAt { get; set; }
        public string OrderNumber { get; set; } = null!;
        public string? CustomerEmail { get; set; }
        public string? CustomerName { get; set; }
    }
}
