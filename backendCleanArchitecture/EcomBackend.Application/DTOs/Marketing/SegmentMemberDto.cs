using System;

namespace EcomBackend.Application.DTOs.Marketing
{
    public class SegmentMemberDto
    {
        public Guid SegmentMemberId { get; set; }
        public Guid CustomerSegmentId { get; set; }
        public string SegmentCode { get; set; } = null!;
        public string SegmentName { get; set; } = null!;
        public Guid CustomerId { get; set; }
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime JoinedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
