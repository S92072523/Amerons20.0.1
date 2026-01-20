using EcomBackend.Domain.Entities.Shipping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Shipping
{
    public interface IShippingChargeTypesRepository
    {
        Task<IEnumerable<ShippingChargeType>> GetAsync();
        Task<ShippingChargeType?> GetByIdAsync(Guid id);
        Task<ShippingChargeType> CreateAsync(ShippingChargeType entity);
        Task<ShippingChargeType?> UpdateAsync(ShippingChargeType entity);
    }
}
