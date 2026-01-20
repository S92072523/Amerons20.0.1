using EcomBackend.Domain.Entities.Inventory;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Inventory
{
    public interface ILotsRepository
    {
        Task<IEnumerable<Lot>> GetAsync();
        Task<Lot?> GetByIdAsync(Guid id);
        Task<Lot> CreateAsync(Lot lot);
        Task<Lot?> UpdateAsync(Lot lot);
    }
}
