using EcomBackend.Domain.Entities.Customers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Customers
{
    public interface ICustomerAddressesRepository
    {
        Task<IEnumerable<CustomerAddress>> GetAsync();
        Task<CustomerAddress?> GetByIdAsync(Guid id);
        Task<CustomerAddress> CreateAsync(CustomerAddress customerAddress);
        Task<CustomerAddress?> UpdateAsync(CustomerAddress customerAddress);
    }
}
