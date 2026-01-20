using EcomBackend.Domain.Entities.Returns;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Returns
{
    public interface IReturnRequestsRepository
    {
        Task<IEnumerable<ReturnRequest>> GetAsync();
        Task<ReturnRequest?> GetByIdAsync(Guid id);
        Task<ReturnRequest> CreateAsync(ReturnRequest returnRequest);
        Task<ReturnRequest?> UpdateAsync(ReturnRequest returnRequest);
    }
}
