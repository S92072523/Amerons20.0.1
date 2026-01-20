using System;

namespace EcomBackend.Domain.Entities.Sales
{
    public class OrderItem
    {
        public Guid OrderId { get; set; }
        public int LineNumber { get; set; }
        public Guid ProductVariantId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineDiscount { get; set; }
        public decimal? LineTotal { get; set; }
        public string? Notes { get; set; }
        public bool IsActive { get; set; }
    }
}
