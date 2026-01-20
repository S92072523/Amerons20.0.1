using System;

namespace EcomBackend.Application.DTOs.Analytics
{
    public class ExperimentVariantDto
    {
        public Guid ExperimentVariantId { get; set; }
        public Guid ExperimentId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public decimal? AllocationPercent { get; set; }
        public bool IsActive { get; set; }
    }
}
