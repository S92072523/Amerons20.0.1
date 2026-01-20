using EcomBackend.Domain.Entities.Inventory;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Inventory
{
    public interface IInventoryReservationsRepository
    {
        Task<IEnumerable<InventoryReservation>> GetAsync();
        Task<InventoryReservation?> GetByIdAsync(Guid id);
        Task<InventoryReservation> CreateAsync(InventoryReservation reservation);
        Task<InventoryReservation?> UpdateAsync(InventoryReservation reservation);
    }
}
