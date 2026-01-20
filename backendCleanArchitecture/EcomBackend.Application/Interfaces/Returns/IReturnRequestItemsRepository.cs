using EcomBackend.Domain.Entities.Returns;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Returns
{
    public interface IReturnRequestItemsRepository
    {
        Task<IEnumerable<ReturnRequestItem>> GetAsync();
        Task<ReturnRequestItem?> GetByIdAsync(Guid returnRequestId, Guid orderId, int orderLineNumber);
        Task<ReturnRequestItem> CreateAsync(ReturnRequestItem item);
        Task<ReturnRequestItem?> UpdateAsync(ReturnRequestItem item);
    }
}
