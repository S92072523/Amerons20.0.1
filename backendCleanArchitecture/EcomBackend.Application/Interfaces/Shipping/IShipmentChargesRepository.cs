using EcomBackend.Domain.Entities.Shipping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Shipping
{
    public interface IShipmentChargesRepository
    {
        Task<IEnumerable<ShipmentCharge>> GetAsync();
        Task<ShipmentCharge?> GetByIdAsync(Guid id);
        Task<ShipmentCharge> CreateAsync(ShipmentCharge entity);
        Task<ShipmentCharge?> UpdateAsync(ShipmentCharge entity);
    }
}
