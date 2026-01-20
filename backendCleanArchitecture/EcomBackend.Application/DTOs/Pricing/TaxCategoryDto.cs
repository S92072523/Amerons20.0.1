using System;

namespace EcomBackend.Application.DTOs.Pricing
{
    public class TaxCategoryDto
    {
        public Guid TaxCategoryId { get; set; }
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
