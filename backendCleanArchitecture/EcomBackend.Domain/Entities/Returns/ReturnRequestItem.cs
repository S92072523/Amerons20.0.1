using System;

namespace EcomBackend.Domain.Entities.Returns
{
    public class ReturnRequestItem
    {
        public Guid ReturnRequestId { get; set; }
        public Guid OrderId { get; set; }
        public int OrderLineNumber { get; set; }
        public int Quantity { get; set; }
        public string Action { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
