using EcomBackend.Domain.Entities.Shipping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Shipping
{
    public interface IShipmentItemsRepository
    {
        Task<IEnumerable<ShipmentItem>> GetAsync();
        Task<ShipmentItem?> GetByIdAsync(Guid shipmentId, Guid orderId, int orderLineNumber);
        Task<ShipmentItem> CreateAsync(ShipmentItem entity);
        Task<ShipmentItem?> UpdateAsync(ShipmentItem entity);
    }
}
