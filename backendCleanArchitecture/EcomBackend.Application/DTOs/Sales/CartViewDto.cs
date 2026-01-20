using System;
using System.Collections.Generic;

namespace EcomBackend.Application.DTOs.Sales
{
    public class CartViewDto
    {
        public Guid CartId { get; set; }
        public string CurrencyCode { get; set; } = "USD";
        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int TotalQuantity { get; set; }
        public decimal Subtotal { get; set; }
        public IReadOnlyList<CartItemDetailDto> Items { get; set; } = Array.Empty<CartItemDetailDto>();
    }
}
