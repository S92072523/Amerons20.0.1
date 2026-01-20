using EcomBackend.Domain.Entities.Customers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Customers
{
    public interface ICustomerListItemsRepository
    {
        Task<IEnumerable<CustomerListItem>> GetAsync();
        Task<CustomerListItem?> GetByIdAsync(Guid listId, Guid productVariantId);
        Task<IEnumerable<CustomerListItem>> GetByListIdAsync(Guid listId);
        Task<CustomerListItem> CreateAsync(CustomerListItem customerListItem);
        Task<CustomerListItem?> UpdateAsync(CustomerListItem customerListItem);
    }
}
