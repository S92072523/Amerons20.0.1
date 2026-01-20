using EcomBackend.Domain.Entities.Inventory;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Inventory
{
    public interface IWarehousesRepository
    {
        Task<IEnumerable<Warehouse>> GetAsync();
        Task<Warehouse?> GetByIdAsync(Guid id);
        Task<Warehouse> CreateAsync(Warehouse warehouse);
        Task<Warehouse?> UpdateAsync(Warehouse warehouse);
    }
}
