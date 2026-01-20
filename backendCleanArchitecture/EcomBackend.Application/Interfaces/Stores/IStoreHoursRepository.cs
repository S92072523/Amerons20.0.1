using EcomBackend.Domain.Entities.Stores;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Stores
{
    public interface IStoreHoursRepository
    {
        Task<IEnumerable<StoreHour>> GetAsync();
        Task<StoreHour?> GetByIdAsync(Guid storeLocationId, int dayOfWeek);
        Task<StoreHour> CreateAsync(StoreHour storeHour);
        Task<StoreHour?> UpdateAsync(StoreHour storeHour);
    }
}
