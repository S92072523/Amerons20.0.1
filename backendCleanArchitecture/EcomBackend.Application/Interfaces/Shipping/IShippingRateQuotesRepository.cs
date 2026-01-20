using EcomBackend.Domain.Entities.Shipping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Shipping
{
    public interface IShippingRateQuotesRepository
    {
        Task<IEnumerable<ShippingRateQuote>> GetAsync();
        Task<ShippingRateQuote?> GetByIdAsync(Guid id);
        Task<ShippingRateQuote> CreateAsync(ShippingRateQuote entity);
        Task<ShippingRateQuote?> UpdateAsync(ShippingRateQuote entity);
    }
}
