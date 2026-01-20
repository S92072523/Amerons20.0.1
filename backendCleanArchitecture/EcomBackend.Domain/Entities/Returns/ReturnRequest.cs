using System;

namespace EcomBackend.Domain.Entities.Returns
{
    public class ReturnRequest
    {
        public Guid ReturnRequestId { get; set; }
        public Guid OrderId { get; set; }
        public bool IsActive { get; set; }
        public string? OrderNumber { get; set; }
        public string ReasonCode { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
