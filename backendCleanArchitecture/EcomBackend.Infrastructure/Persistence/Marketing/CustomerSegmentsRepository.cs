using Dapper;
using EcomBackend.Application.Interfaces.Marketing;
using EcomBackend.Domain.Entities.Marketing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Marketing
{
    public class CustomerSegmentsRepository : ICustomerSegmentsRepository
    {
        private readonly string _cs;
        public CustomerSegmentsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<CustomerSegment>> GetAsync()
        {
            const string sql = @"
                SELECT cs.CustomerSegmentId,
                       cs.Code,
                       cs.Name,
                       CAST(NULL AS NVARCHAR(500)) AS Description,
                       cs.IsActive,
                       COUNT(sm.CustomerId) AS MemberCount
                FROM Marketing.CustomerSegments cs
                LEFT JOIN Marketing.SegmentMembers sm
                  ON sm.CustomerSegmentId = cs.CustomerSegmentId
                  AND sm.IsActive = 1
                GROUP BY cs.CustomerSegmentId, cs.Code, cs.Name, cs.IsActive
                ORDER BY cs.Code";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<CustomerSegment>(sql);
        }

        public async Task<CustomerSegment> CreateAsync(CustomerSegment segment)
        {
            const string sql = @"
                INSERT INTO Marketing.CustomerSegments (CustomerSegmentId, Code, Name, IsActive)
                OUTPUT INSERTED.*
                VALUES (@CustomerSegmentId, @Code, @Name, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<CustomerSegment>(sql, segment);
        }

        public async Task<CustomerSegment?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT CustomerSegmentId, Code, Name, IsActive
                FROM Marketing.CustomerSegments
                WHERE CustomerSegmentId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerSegment>(sql, new { id });
        }

        public async Task<CustomerSegment?> UpdateAsync(CustomerSegment segment)
        {
            const string sql = @"
                UPDATE Marketing.CustomerSegments
                SET Code = @Code,
                    Name = @Name,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE CustomerSegmentId = @CustomerSegmentId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerSegment>(sql, segment);
        }
    }
}
