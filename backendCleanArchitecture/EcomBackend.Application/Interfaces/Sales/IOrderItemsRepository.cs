using EcomBackend.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Sales
{
    public interface IOrderItemsRepository
    {
        Task<IEnumerable<OrderItem>> GetAsync();
        Task<OrderItem?> GetByIdAsync(Guid orderId, int lineNumber);
        Task<OrderItem> CreateAsync(OrderItem item);
        Task<OrderItem?> UpdateAsync(OrderItem item);
    }
}
