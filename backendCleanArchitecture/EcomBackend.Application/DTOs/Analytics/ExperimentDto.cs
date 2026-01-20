using System;

namespace EcomBackend.Application.DTOs.Analytics
{
    public class ExperimentDto
    {
        public Guid ExperimentId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Status { get; set; } = null!;
        public DateTime StartsAt { get; set; }
        public DateTime? EndsAt { get; set; }
        public bool IsActive { get; set; }
    }
}
