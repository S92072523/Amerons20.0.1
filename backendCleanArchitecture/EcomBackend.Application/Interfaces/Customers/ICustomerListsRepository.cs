using EcomBackend.Domain.Entities.Customers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Customers
{
    public interface ICustomerListsRepository
    {
        Task<IEnumerable<CustomerList>> GetAsync();
        Task<CustomerList?> GetByIdAsync(Guid id);
        Task<IEnumerable<CustomerList>> GetByCustomerIdAsync(Guid customerId);
        Task<CustomerList> CreateAsync(CustomerList customerList);
        Task<CustomerList?> UpdateAsync(CustomerList customerList);
    }
}
