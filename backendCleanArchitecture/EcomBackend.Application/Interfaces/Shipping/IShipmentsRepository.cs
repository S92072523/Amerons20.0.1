using EcomBackend.Domain.Entities.Shipping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Shipping
{
    public interface IShipmentsRepository
    {
        Task<IEnumerable<Shipment>> GetAsync();
        Task<Shipment?> GetByIdAsync(Guid id);
        Task<Shipment> CreateAsync(Shipment shipment);
        Task<Shipment?> UpdateAsync(Shipment shipment);
    }
}
