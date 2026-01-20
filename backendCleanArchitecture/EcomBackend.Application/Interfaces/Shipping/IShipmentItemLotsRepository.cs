using EcomBackend.Domain.Entities.Shipping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Shipping
{
    public interface IShipmentItemLotsRepository
    {
        Task<IEnumerable<ShipmentItemLot>> GetAsync();
        Task<ShipmentItemLot?> GetByIdAsync(Guid shipmentId, Guid orderId, int orderLineNumber, Guid lotId);
        Task<ShipmentItemLot> CreateAsync(ShipmentItemLot entity);
        Task<ShipmentItemLot?> UpdateAsync(ShipmentItemLot entity);
    }
}
