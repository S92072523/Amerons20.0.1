using EcomBackend.Domain.Entities.Customers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Customers
{
    public interface ICustomerAccountsRepository
    {
        Task<IEnumerable<CustomerAccount>> GetAsync();
        Task<CustomerAccount?> GetByIdAsync(Guid id);
        Task<CustomerAccount> CreateAsync(CustomerAccount customerAccount);
        Task<CustomerAccount?> UpdateAsync(CustomerAccount customerAccount);
        Task<CustomerAccount?> GetByEmailAsync(string email);
    }
}
