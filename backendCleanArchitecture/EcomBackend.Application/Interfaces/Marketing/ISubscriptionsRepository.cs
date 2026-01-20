using EcomBackend.Domain.Entities.Marketing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Marketing
{
    public interface ISubscriptionsRepository
    {
        Task<IEnumerable<Subscription>> GetAsync();
        Task<Subscription?> GetByIdAsync(Guid id);
        Task<Subscription> CreateAsync(Subscription subscription);
        Task<Subscription?> UpdateAsync(Subscription subscription);
    }
}
