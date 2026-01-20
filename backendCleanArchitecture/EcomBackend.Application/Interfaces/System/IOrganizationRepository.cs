using EcomBackend.Domain.Entities.Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.System
{
    public interface IOrganizationRepository
    {
        Task<IEnumerable<Organization>> GetAsync();
        Task<Organization?> GetByIdAsync(Guid id);
        Task<Organization> CreateAsync(Organization organization);
        Task<Organization?> UpdateAsync(Organization organization);
    }
}
