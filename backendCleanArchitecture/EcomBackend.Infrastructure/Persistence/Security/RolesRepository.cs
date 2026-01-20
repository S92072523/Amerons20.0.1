using Dapper;
using EcomBackend.Application.Interfaces.Security;
using EcomBackend.Domain.Entities.Security;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Security
{
    public class RolesRepository : IRolesRepository
    {
        private readonly string _cs;
        public RolesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Role>> GetAsync()
        {
            const string sql = @"
                SELECT r.RoleId,
                       r.OrganizationScopeId,
                       o.DisplayName AS OrganizationName,
                       r.Name,
                       r.IsActive
                FROM Security.Roles r
                LEFT JOIN Core.Organizations o ON o.OrganizationId = r.OrganizationScopeId
                ORDER BY r.Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Role>(sql);
        }

        public async Task<Role> CreateAsync(Role role)
        {
            const string sql = @"
                INSERT INTO Security.Roles (RoleId, OrganizationScopeId, Name, IsActive)
                OUTPUT INSERTED.RoleId, INSERTED.OrganizationScopeId, INSERTED.Name, INSERTED.IsActive
                VALUES (@RoleId, @OrganizationScopeId, @Name, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Role>(sql, role);
        }

        public async Task<Role?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT RoleId, OrganizationScopeId, Name, IsActive
                FROM Security.Roles
                WHERE RoleId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Role>(sql, new { id });
        }

        public async Task<Role?> UpdateAsync(Role role)
        {
            const string sql = @"
                UPDATE Security.Roles
                SET OrganizationScopeId = @OrganizationScopeId,
                    Name = @Name,
                    IsActive = @IsActive
                OUTPUT INSERTED.RoleId, INSERTED.OrganizationScopeId, INSERTED.Name, INSERTED.IsActive
                WHERE RoleId = @RoleId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Role>(sql, role);
        }
    }
}
