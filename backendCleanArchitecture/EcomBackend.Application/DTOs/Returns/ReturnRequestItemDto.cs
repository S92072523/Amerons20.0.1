using System;

namespace EcomBackend.Application.DTOs.Returns
{
    public class ReturnRequestItemDto
    {
        public Guid ReturnRequestId { get; set; }
        public Guid OrderId { get; set; }
        public int OrderLineNumber { get; set; }
        public int Quantity { get; set; }
        public string Action { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}

