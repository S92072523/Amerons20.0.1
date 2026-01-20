using System;

namespace EcomBackend.Domain.Entities.Pricing
{
    public class TaxCategoryProduct
    {
        public Guid TaxCategoryId { get; set; }
        public string TaxCategoryCode { get; set; } = null!;
        public string? TaxCategoryDescription { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string SkuRoot { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string CountryOfOriginCode { get; set; } = null!;
        public bool ProductIsActive { get; set; }
    }
}
