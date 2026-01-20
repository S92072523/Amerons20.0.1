using EcomBackend.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Sales
{
    public interface IOrderStatusHistoryRepository
    {
        Task<IEnumerable<OrderStatusHistory>> GetAsync();
        Task<OrderStatusHistory?> GetByIdAsync(Guid orderId, int sequenceNumber);
        Task<OrderStatusHistory> CreateAsync(OrderStatusHistory item);
        Task<OrderStatusHistory?> UpdateAsync(OrderStatusHistory item);
    }
}
