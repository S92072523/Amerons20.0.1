using System;

namespace EcomBackend.Domain.Entities.Sales
{
    public class CartItem
    {
        public Guid CartId { get; set; }
        public int LineNumber { get; set; }
        public Guid ProductVariantId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? ConfigurationJson { get; set; }
        public bool IsActive { get; set; }
    }
}
