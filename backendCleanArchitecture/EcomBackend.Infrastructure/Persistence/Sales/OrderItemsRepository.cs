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
    public class OrderItemsRepository : IOrderItemsRepository
    {
        private readonly string _cs;
        public OrderItemsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<OrderItem>> GetAsync()
        {
            const string sql = @"
                SELECT OrderId, LineNumber, ProductVariantId, Quantity, UnitPrice, LineDiscount, LineTotal, Notes, IsActive
                FROM Sales.OrderItems
                ORDER BY OrderId, LineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<OrderItem>(sql);
        }

        public async Task<OrderItem?> GetByIdAsync(Guid orderId, int lineNumber)
        {
            const string sql = "SELECT * FROM Sales.OrderItems WHERE OrderId = @orderId AND LineNumber = @lineNumber";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<OrderItem>(sql, new { orderId, lineNumber });
        }

        public async Task<OrderItem> CreateAsync(OrderItem item)
        {
            const string sql = @"
                INSERT INTO Sales.OrderItems (OrderId, LineNumber, ProductVariantId, Quantity, UnitPrice, LineDiscount, LineTotal, Notes, IsActive)
                OUTPUT INSERTED.OrderId, INSERTED.LineNumber, INSERTED.ProductVariantId, INSERTED.Quantity, INSERTED.UnitPrice, INSERTED.LineDiscount, INSERTED.LineTotal, INSERTED.Notes, INSERTED.IsActive
                VALUES (@OrderId, @LineNumber, @ProductVariantId, @Quantity, @UnitPrice, @LineDiscount, @LineTotal, @Notes, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<OrderItem>(sql, item);
        }

        public async Task<OrderItem?> UpdateAsync(OrderItem item)
        {
            const string sql = @"
                UPDATE Sales.OrderItems
                SET ProductVariantId = @ProductVariantId,
                    Quantity = @Quantity,
                    UnitPrice = @UnitPrice,
                    LineDiscount = @LineDiscount,
                    LineTotal = @LineTotal,
                    Notes = @Notes,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE OrderId = @OrderId AND LineNumber = @LineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<OrderItem>(sql, item);
        }
    }
}
