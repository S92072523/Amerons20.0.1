using EcomBackend.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Sales
{
    public interface IOrdersRepository
    {
        Task<IEnumerable<Order>> GetAsync();
        Task<Order?> GetByIdAsync(Guid id);
        Task<IEnumerable<Order>> FindByEmailAndPostalAsync(string email, string postalCode);
        Task<Order> CreateAsync(Order order);
        Task<Order?> UpdateAsync(Order order);
    }
}
