using EcomBackend.Domain.Entities.Shipping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Shipping
{
    public interface IShippingCarriersRepository
    {
        Task<IEnumerable<ShippingCarrier>> GetAsync();
        Task<ShippingCarrier?> GetByIdAsync(Guid id);
        Task<ShippingCarrier> CreateAsync(ShippingCarrier shippingCarrier);
        Task<ShippingCarrier?> UpdateAsync(ShippingCarrier shippingCarrier);
    }
}
