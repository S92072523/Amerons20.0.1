using Dapper;
using EcomBackend.Application.Interfaces.Returns;
using EcomBackend.Domain.Entities.Returns;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Returns
{
    public class ReturnRequestsRepository : IReturnRequestsRepository
    {
        private readonly string _cs;
        public ReturnRequestsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ReturnRequest>> GetAsync()
        {
         const string sql = @"
          SELECT rr.ReturnRequestId,
              rr.OrderId,
              o.OrderNumber,
              rr.ReasonCode,
              rr.Status,
              rr.IsActive,
              rr.CreatedAt
          FROM Returns.ReturnRequests rr
          LEFT JOIN Sales.Orders o ON o.OrderId = rr.OrderId
          ORDER BY rr.CreatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ReturnRequest>(sql);
        }

        public async Task<ReturnRequest> CreateAsync(ReturnRequest returnRequest)
        {
            const string sql = @"
                INSERT INTO Returns.ReturnRequests (ReturnRequestId, OrderId, ReasonCode, Status, IsActive, CreatedAt)
                OUTPUT INSERTED.*
                VALUES (@ReturnRequestId, @OrderId, @ReasonCode, @Status, @IsActive, GETUTCDATE())";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ReturnRequest>(sql, returnRequest);
        }

        public async Task<ReturnRequest?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ReturnRequestId, OrderId, ReasonCode, Status, IsActive, CreatedAt
                FROM Returns.ReturnRequests
                WHERE ReturnRequestId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ReturnRequest>(sql, new { id });
        }

        public async Task<ReturnRequest?> UpdateAsync(ReturnRequest returnRequest)
        {
            const string sql = @"
                UPDATE Returns.ReturnRequests
                SET OrderId = @OrderId,
                    ReasonCode = @ReasonCode,
                    Status = @Status,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ReturnRequestId = @ReturnRequestId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ReturnRequest>(sql, returnRequest);
        }
    }
}
