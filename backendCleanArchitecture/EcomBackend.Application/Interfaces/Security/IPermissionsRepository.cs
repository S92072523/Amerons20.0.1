using EcomBackend.Domain.Entities.Security;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Security
{
    public interface IPermissionsRepository
    {
        Task<IEnumerable<Permission>> GetAsync();
        Task<Permission?> GetByIdAsync(Guid id);
        Task<Permission> CreateAsync(Permission permission);
        Task<Permission?> UpdateAsync(Permission permission);
    }
}
