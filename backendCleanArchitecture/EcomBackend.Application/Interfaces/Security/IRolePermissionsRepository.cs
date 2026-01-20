using EcomBackend.Domain.Entities.Security;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Security
{
    public interface IRolePermissionsRepository
    {
        Task<IEnumerable<RolePermission>> GetAsync();
        Task<RolePermission?> GetByIdAsync(Guid roleId, Guid permissionId);
        Task<RolePermission> CreateAsync(RolePermission rolePermission);
        Task<RolePermission?> UpdateAsync(RolePermission rolePermission);
    }
}
