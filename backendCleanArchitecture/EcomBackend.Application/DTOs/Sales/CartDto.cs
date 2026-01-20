using System;

namespace EcomBackend.Application.DTOs.Sales
{
    public class CartDto
    {
        public Guid CartId { get; set; }
        public Guid? CustomerId { get; set; }
        public bool IsActive { get; set; }
        public string? SessionId { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerName { get; set; }
    }
}
