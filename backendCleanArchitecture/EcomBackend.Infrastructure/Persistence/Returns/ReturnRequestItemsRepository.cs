using Dapper;
using EcomBackend.Application.Interfaces.Returns;
using EcomBackend.Domain.Entities.Returns;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Returns
{
    public class ReturnRequestItemsRepository : IReturnRequestItemsRepository
    {
        private readonly string _cs;
        public ReturnRequestItemsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ReturnRequestItem>> GetAsync()
        {
            const string sql = @"
                SELECT rri.ReturnRequestId,
                       rri.OrderId,
                       rri.OrderLineNumber,
                       rri.Quantity,
                       rri.Action,
                       rri.IsActive
                FROM Returns.ReturnRequestItems rri
                ORDER BY rri.ReturnRequestId, rri.OrderLineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ReturnRequestItem>(sql);
        }

        public async Task<ReturnRequestItem> CreateAsync(ReturnRequestItem item)
        {
            const string sql = @"
                INSERT INTO Returns.ReturnRequestItems (ReturnRequestId, OrderId, OrderLineNumber, Quantity, Action, IsActive)
                OUTPUT INSERTED.*
                VALUES (@ReturnRequestId, @OrderId, @OrderLineNumber, @Quantity, @Action, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ReturnRequestItem>(sql, item);
        }

        public async Task<ReturnRequestItem?> GetByIdAsync(Guid returnRequestId, Guid orderId, int orderLineNumber)
        {
            const string sql = @"
                SELECT ReturnRequestId, OrderId, OrderLineNumber, Quantity, Action, IsActive
                FROM Returns.ReturnRequestItems
                WHERE ReturnRequestId = @returnRequestId AND OrderId = @orderId AND OrderLineNumber = @orderLineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ReturnRequestItem>(sql, new { returnRequestId, orderId, orderLineNumber });
        }

        public async Task<ReturnRequestItem?> UpdateAsync(ReturnRequestItem item)
        {
            const string sql = @"
                UPDATE Returns.ReturnRequestItems
                SET Quantity = @Quantity,
                    Action = @Action,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ReturnRequestId = @ReturnRequestId AND OrderId = @OrderId AND OrderLineNumber = @OrderLineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ReturnRequestItem>(sql, item);
        }
    }
}
