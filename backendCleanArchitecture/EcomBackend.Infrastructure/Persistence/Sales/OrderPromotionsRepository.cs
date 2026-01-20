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
    public class OrderPromotionsRepository : IOrderPromotionsRepository
    {
        private readonly string _cs;
        public OrderPromotionsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<OrderPromotion>> GetAsync()
        {
            const string sql = @"
                SELECT OrderId, PromotionId, Code, DiscountAmount, IsActive
                FROM Sales.OrderPromotions
                ORDER BY OrderId, PromotionId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<OrderPromotion>(sql);
        }

        public async Task<OrderPromotion?> GetByIdAsync(Guid orderId, Guid promotionId)
        {
            const string sql = "SELECT * FROM Sales.OrderPromotions WHERE OrderId = @orderId AND PromotionId = @promotionId";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<OrderPromotion>(sql, new { orderId, promotionId });
        }

        public async Task<OrderPromotion> CreateAsync(OrderPromotion item)
        {
            const string sql = @"
                INSERT INTO Sales.OrderPromotions (OrderId, PromotionId, Code, DiscountAmount, IsActive)
                OUTPUT INSERTED.OrderId, INSERTED.PromotionId, INSERTED.Code, INSERTED.DiscountAmount, INSERTED.IsActive
                VALUES (@OrderId, @PromotionId, @Code, @DiscountAmount, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<OrderPromotion>(sql, item);
        }

        public async Task<OrderPromotion?> UpdateAsync(OrderPromotion item)
        {
            const string sql = @"
                UPDATE Sales.OrderPromotions
                SET Code = @Code,
                    DiscountAmount = @DiscountAmount,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE OrderId = @OrderId AND PromotionId = @PromotionId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<OrderPromotion>(sql, item);
        }
    }
}
