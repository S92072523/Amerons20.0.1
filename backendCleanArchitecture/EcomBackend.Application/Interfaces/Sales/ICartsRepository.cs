using EcomBackend.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Sales
{
    public interface ICartsRepository
    {
        Task<IEnumerable<Cart>> GetAsync();
        Task<Cart?> GetByIdAsync(Guid id);
        Task<Cart?> GetByCustomerIdAsync(Guid customerId);
        Task<Cart?> GetBySessionIdAsync(string sessionId);
        Task<Cart> CreateAsync(Cart cart);
        Task<Cart?> UpdateAsync(Cart cart);
    }
}
