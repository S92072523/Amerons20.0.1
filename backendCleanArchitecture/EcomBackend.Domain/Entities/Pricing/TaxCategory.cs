using System;

namespace EcomBackend.Domain.Entities.Pricing
{
    public class TaxCategory
    {
        public Guid TaxCategoryId { get; set; }
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
