using System;

namespace EcomBackend.Domain.Entities.Marketing
{
    public class CustomerSegment
    {
        public Guid CustomerSegmentId { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int MemberCount { get; set; }
    }
}
