using Dapper;
using EcomBackend.Application.Interfaces.Marketing;
using EcomBackend.Domain.Entities.Marketing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Marketing
{
    public class SegmentMembersRepository : ISegmentMembersRepository
    {
        private readonly string _cs;
        public SegmentMembersRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<SegmentMember>> GetAsync()
        {
            const string sql = @"
                SELECT CAST(SUBSTRING(HASHBYTES('SHA1', 
                             CONCAT(CONVERT(NVARCHAR(36), sm.CustomerSegmentId), '-', CONVERT(NVARCHAR(36), sm.CustomerId))), 1, 16)
                             AS UNIQUEIDENTIFIER) AS SegmentMemberId,
                       sm.CustomerSegmentId,
                       cs.Code AS SegmentCode,
                       cs.Name AS SegmentName,
                       sm.CustomerId,
                       ca.Email,
                       ca.FirstName,
                       ca.LastName,
                       ca.CreatedAt AS JoinedAt,
                       sm.IsActive
                FROM Marketing.SegmentMembers sm
                INNER JOIN Marketing.CustomerSegments cs ON cs.CustomerSegmentId = sm.CustomerSegmentId
                INNER JOIN Customers.CustomerAccounts ca ON ca.CustomerId = sm.CustomerId
                ORDER BY cs.Name, ca.Email";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<SegmentMember>(sql);
        }

        public async Task<SegmentMember> CreateAsync(SegmentMember member)
        {
            const string sql = @"
                INSERT INTO Marketing.SegmentMembers (CustomerSegmentId, CustomerId, IsActive)
                VALUES (@CustomerSegmentId, @CustomerId, @IsActive);
                SELECT @CustomerSegmentId AS CustomerSegmentId, @CustomerId AS CustomerId, @IsActive AS IsActive";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<SegmentMember>(sql, member);
        }

        public async Task<SegmentMember?> GetByIdAsync(Guid customerSegmentId, Guid customerId)
        {
            const string sql = @"
                SELECT CustomerSegmentId, CustomerId, IsActive
                FROM Marketing.SegmentMembers
                WHERE CustomerSegmentId = @customerSegmentId AND CustomerId = @customerId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<SegmentMember>(sql, new { customerSegmentId, customerId });
        }

        public async Task<SegmentMember?> UpdateAsync(SegmentMember member)
        {
            const string sql = @"
                UPDATE Marketing.SegmentMembers
                SET IsActive = @IsActive
                OUTPUT INSERTED.CustomerSegmentId, INSERTED.CustomerId, INSERTED.IsActive
                WHERE CustomerSegmentId = @CustomerSegmentId AND CustomerId = @CustomerId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<SegmentMember>(sql, member);
        }
    }
}
