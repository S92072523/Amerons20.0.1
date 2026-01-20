using Dapper;
using EcomBackend.Application.Interfaces.Sales;
using EcomBackend.Domain.Entities.Sales;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Sales
{
    public class OrderStatusHistoryRepository : IOrderStatusHistoryRepository
    {
        private readonly string _cs;
        public OrderStatusHistoryRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<OrderStatusHistory>> GetAsync()
        {
            const string sql = @"
                SELECT OrderId, SequenceNumber, Status, ChangedAt, ChangedByUserId, IsActive
                FROM Sales.OrderStatusHistory
                ORDER BY OrderId, SequenceNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<OrderStatusHistory>(sql);
        }

        public async Task<OrderStatusHistory?> GetByIdAsync(Guid orderId, int sequenceNumber)
        {
            const string sql = "SELECT * FROM Sales.OrderStatusHistory WHERE OrderId = @orderId AND SequenceNumber = @sequenceNumber";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<OrderStatusHistory>(sql, new { orderId, sequenceNumber });
        }

        public async Task<OrderStatusHistory> CreateAsync(OrderStatusHistory item)
        {
            const string sql = @"
                INSERT INTO Sales.OrderStatusHistory (OrderId, SequenceNumber, Status, ChangedAt, ChangedByUserId, IsActive)
                OUTPUT INSERTED.OrderId, INSERTED.SequenceNumber, INSERTED.Status, INSERTED.ChangedAt, INSERTED.ChangedByUserId, INSERTED.IsActive
                VALUES (@OrderId, @SequenceNumber, @Status, @ChangedAt, @ChangedByUserId, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<OrderStatusHistory>(sql, item);
        }

        public async Task<OrderStatusHistory?> UpdateAsync(OrderStatusHistory item)
        {
            const string sql = @"
                UPDATE Sales.OrderStatusHistory
                SET Status = @Status,
                    ChangedAt = @ChangedAt,
                    ChangedByUserId = @ChangedByUserId,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE OrderId = @OrderId AND SequenceNumber = @SequenceNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<OrderStatusHistory>(sql, item);
        }
    }
}
