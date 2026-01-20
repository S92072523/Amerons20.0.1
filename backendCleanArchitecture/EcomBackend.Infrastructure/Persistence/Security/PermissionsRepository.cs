using Dapper;
using EcomBackend.Application.Interfaces.Security;
using EcomBackend.Domain.Entities.Security;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Security
{
    public class PermissionsRepository : IPermissionsRepository
    {
        private readonly string _cs;
        public PermissionsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Permission>> GetAsync()
        {
            const string sql = @"
                SELECT PermissionId,
                       Code,
                       Description,
                       IsActive
                FROM Security.Permissions
                ORDER BY Code";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Permission>(sql);
        }

        public async Task<Permission> CreateAsync(Permission permission)
        {
            const string sql = @"
                INSERT INTO Security.Permissions (PermissionId, Code, Description, IsActive)
                OUTPUT INSERTED.PermissionId, INSERTED.Code, INSERTED.Description, INSERTED.IsActive
                VALUES (@PermissionId, @Code, @Description, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Permission>(sql, permission);
        }

        public async Task<Permission?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT PermissionId, Code, Description, IsActive
                FROM Security.Permissions
                WHERE PermissionId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Permission>(sql, new { id });
        }

        public async Task<Permission?> UpdateAsync(Permission permission)
        {
            const string sql = @"
                UPDATE Security.Permissions
                SET Code = @Code,
                    Description = @Description,
                    IsActive = @IsActive
                OUTPUT INSERTED.PermissionId, INSERTED.Code, INSERTED.Description, INSERTED.IsActive
                WHERE PermissionId = @PermissionId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Permission>(sql, permission);
        }
    }
}
