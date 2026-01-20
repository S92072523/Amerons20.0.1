using System;

namespace EcomBackend.Application.DTOs.Sales
{
    public class OrderPromotionDto
    {
        public Guid OrderId { get; set; }
        public Guid PromotionId { get; set; }
        public string Code { get; set; } = null!;
        public decimal DiscountAmount { get; set; }
        public bool IsActive { get; set; }
    }
}
