using System;

namespace EcomBackend.Application.DTOs.Operations
{
    public class ProductRecallDto
    {
        public Guid ProductRecallId { get; set; }
        public string RecallCode { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public Guid? ProductVariantId { get; set; }
        public string? VariantSku { get; set; }
        public Guid? LotId { get; set; }
        public string? LotNumber { get; set; }
        public string Status { get; set; } = null!;
        public string? InitiatedBy { get; set; }
        public DateTime InitiatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
