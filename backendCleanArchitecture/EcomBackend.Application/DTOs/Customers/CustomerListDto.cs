using System;

namespace EcomBackend.Application.DTOs.Customers
{
    public class CustomerListDto
    {
        public Guid ListId { get; set; }
        public Guid CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string ListType { get; set; } = null!;
        public string Name { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
