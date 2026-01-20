using System;

namespace EcomBackend.Application.DTOs.Pricing
{
    public class PromotionDto
    {
        public Guid PromotionId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string PromotionType { get; set; } = null!;
        public decimal Value { get; set; }
        public DateTime StartsAt { get; set; }
        public DateTime? EndsAt { get; set; }
        public bool Stackable { get; set; }
        public bool IsActive { get; set; }
    }
}
