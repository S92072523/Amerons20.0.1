using System;

namespace EcomBackend.Domain.Entities.Sales
{
    public class OrderPromotion
    {
        public Guid OrderId { get; set; }
        public Guid PromotionId { get; set; }
        public string Code { get; set; } = null!;
        public decimal DiscountAmount { get; set; }
        public bool IsActive { get; set; }
    }
}
