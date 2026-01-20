using Dapper;
using EcomBackend.Application.Interfaces.Operations;
using EcomBackend.Domain.Entities.Operations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Operations
{
    public class AuditLogsRepository : IAuditLogsRepository
    {
        private readonly string _cs;
        public AuditLogsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<AuditLog>> GetAsync()
        {
            const string sql = @"
                SELECT al.AuditLogId,
                       al.UserId,
                       u.Email           AS UserEmail,
                       u.GivenName       AS UserGivenName,
                       u.FamilyName      AS UserFamilyName,
                       al.EntityType,
                       al.EntityId,
                       al.Action,
                       al.ChangesJson,
                       al.CreatedAt,
                       al.IsActive
                FROM Operations.AuditLogs al
                LEFT JOIN Core.Users u ON u.UserId = al.UserId
                ORDER BY al.CreatedAt DESC;";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<AuditLog>(sql);
        }
    }
}
