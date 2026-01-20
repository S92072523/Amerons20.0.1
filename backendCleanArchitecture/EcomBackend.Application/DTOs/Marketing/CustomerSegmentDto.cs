using System;

namespace EcomBackend.Application.DTOs.Marketing
{
    public class CustomerSegmentDto
    {
        public Guid CustomerSegmentId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int MemberCount { get; set; }
    }
}
