using Dapper;
using EcomBackend.Application.Interfaces.Security;
using EcomBackend.Domain.Entities.Security;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Security
{
    public class RolePermissionsRepository : IRolePermissionsRepository
    {
        private readonly string _cs;
        public RolePermissionsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<RolePermission>> GetAsync()
        {
            const string sql = @"
                SELECT CONCAT(CONVERT(varchar(36), rp.RoleId), '-', CONVERT(varchar(36), rp.PermissionId)) AS RolePermissionId,
                       rp.RoleId,
                       r.OrganizationScopeId,
                       o.DisplayName AS OrganizationName,
                       r.Name AS RoleName,
                       rp.PermissionId,
                       p.Code AS PermissionCode,
                       p.Description AS PermissionDescription
                FROM Security.RolePermissions rp
                INNER JOIN Security.Roles r ON rp.RoleId = r.RoleId
                LEFT JOIN Core.Organizations o ON o.OrganizationId = r.OrganizationScopeId
                INNER JOIN Security.Permissions p ON rp.PermissionId = p.PermissionId
                ORDER BY r.Name, p.Code";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<RolePermission>(sql);
        }

        public async Task<RolePermission> CreateAsync(RolePermission rolePermission)
        {
            const string sql = @"
                INSERT INTO Security.RolePermissions (RoleId, PermissionId)
                VALUES (@RoleId, @PermissionId);
                SELECT CONCAT(CONVERT(varchar(36), @RoleId), '-', CONVERT(varchar(36), @PermissionId)) AS RolePermissionId,
                       @RoleId AS RoleId, @PermissionId AS PermissionId";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<RolePermission>(sql, rolePermission);
        }

        public async Task<RolePermission?> GetByIdAsync(Guid roleId, Guid permissionId)
        {
            const string sql = @"
                SELECT RoleId, PermissionId
                FROM Security.RolePermissions
                WHERE RoleId = @roleId AND PermissionId = @permissionId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<RolePermission>(sql, new { roleId, permissionId });
        }

        public async Task<RolePermission?> UpdateAsync(RolePermission rolePermission)
        {
            // RolePermissions is a junction table with no updatable fields beyond the composite key
            // Simply return the existing record if it exists
            return await GetByIdAsync(rolePermission.RoleId, rolePermission.PermissionId);
        }
    }
}
