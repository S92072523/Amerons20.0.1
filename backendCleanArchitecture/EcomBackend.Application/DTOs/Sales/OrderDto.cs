using System;

namespace EcomBackend.Application.DTOs.Sales
{
    public class OrderDto
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = null!;
        public Guid? CustomerId { get; set; }
        public bool IsActive { get; set; }
        public Guid BillingAddressId { get; set; }
        public Guid ShippingAddressId { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public decimal SubtotalAmount { get; set; }
        public decimal ShippingAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public string Channel { get; set; } = null!;
        public string FulfillmentType { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime PlacedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerName { get; set; }
        // Latest status from OrderStatusHistory (most recent change)
        public string? LatestStatus { get; set; }
    }
}
