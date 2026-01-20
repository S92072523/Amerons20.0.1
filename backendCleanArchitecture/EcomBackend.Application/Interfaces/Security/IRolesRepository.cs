using EcomBackend.Domain.Entities.Security;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Security
{
    public interface IRolesRepository
    {
        Task<IEnumerable<Role>> GetAsync();
        Task<Role?> GetByIdAsync(Guid id);
        Task<Role> CreateAsync(Role role);
        Task<Role?> UpdateAsync(Role role);
    }
}
