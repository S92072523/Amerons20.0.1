using EcomBackend.Domain.Entities.Shipping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Shipping
{
    public interface IShippingRateQuoteChargesRepository
    {
        Task<IEnumerable<ShippingRateQuoteCharge>> GetAsync();
        Task<ShippingRateQuoteCharge?> GetByIdAsync(Guid id);
        Task<ShippingRateQuoteCharge> CreateAsync(ShippingRateQuoteCharge charge);
        Task<ShippingRateQuoteCharge?> UpdateAsync(ShippingRateQuoteCharge charge);
    }
}
