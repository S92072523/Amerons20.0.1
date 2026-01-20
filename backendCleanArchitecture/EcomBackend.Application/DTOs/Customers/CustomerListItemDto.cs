using System;

namespace EcomBackend.Application.DTOs.Customers
{
    public class CustomerListItemDto
    {
        public Guid ListId { get; set; }
        public Guid ProductVariantId { get; set; }
        public string? ListName { get; set; }
        public string? VariantSku { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public string? Note { get; set; }
        public bool IsActive { get; set; }
        public Guid? ProductId { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? UnitPrice { get; set; }
    }
}
