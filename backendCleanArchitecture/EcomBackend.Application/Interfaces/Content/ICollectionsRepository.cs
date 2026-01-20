using EcomBackend.Domain.Entities.Content;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Content
{
    public interface ICollectionsRepository
    {
        Task<IEnumerable<Collection>> GetAsync();
        Task<Collection?> GetByIdAsync(Guid id);
        Task<Collection> CreateAsync(Collection collection);
        Task<Collection?> UpdateAsync(Collection collection);
    }
}
