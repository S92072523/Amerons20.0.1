using System;

namespace EcomBackend.Application.DTOs.Operations
{
    public class DocumentLinkDto
    {
        public Guid DocumentLinkId { get; set; }
        public string OwnerType { get; set; } = null!;
        public Guid OwnerId { get; set; }
        public string Kind { get; set; } = null!;
        public string Url { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
