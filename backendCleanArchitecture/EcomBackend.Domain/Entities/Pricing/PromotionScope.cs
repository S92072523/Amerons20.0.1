using System;

namespace EcomBackend.Domain.Entities.Pricing
{
    public class PromotionScope
    {
        public Guid PromotionScopeId { get; set; }
        public Guid PromotionId { get; set; }
        public string PromotionCode { get; set; } = null!;
        public string PromotionName { get; set; } = null!;
        public string ScopeType { get; set; } = null!;
        public Guid? ScopeReferenceId { get; set; }
        public string? ScopeReferenceName { get; set; }
        public bool IsActive { get; set; }
    }
}
