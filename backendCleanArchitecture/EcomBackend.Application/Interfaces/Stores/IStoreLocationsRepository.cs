using EcomBackend.Domain.Entities.Stores;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Stores
{
    public interface IStoreLocationsRepository
    {
        Task<IEnumerable<StoreLocation>> GetAsync();
        Task<StoreLocation?> GetByIdAsync(Guid id);
        Task<StoreLocation> CreateAsync(StoreLocation location);
        Task<StoreLocation?> UpdateAsync(StoreLocation location);
    }
}
