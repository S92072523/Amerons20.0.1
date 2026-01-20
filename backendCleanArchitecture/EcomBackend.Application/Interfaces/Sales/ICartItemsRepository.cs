using EcomBackend.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Sales
{
    public interface ICartItemsRepository
    {
        Task<IEnumerable<CartItem>> GetAsync();
        Task<CartItem?> GetByIdAsync(Guid cartId, int lineNumber);
        Task<IEnumerable<CartItem>> GetByCartIdAsync(Guid cartId);
        Task<CartItem> CreateAsync(CartItem item);
        Task<CartItem?> UpdateAsync(CartItem item);
    }
}
