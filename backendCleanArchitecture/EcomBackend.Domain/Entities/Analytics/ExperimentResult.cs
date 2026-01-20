using System;

namespace EcomBackend.Domain.Entities.Analytics
{
    public class ExperimentResult
    {
        public Guid ExperimentId { get; set; }
        public string ExperimentName { get; set; } = null!;
        public Guid ExperimentVariantId { get; set; }
        public string VariantName { get; set; } = null!;
        public long ExposureCount { get; set; }
        public bool IsActive { get; set; }
    }
}
