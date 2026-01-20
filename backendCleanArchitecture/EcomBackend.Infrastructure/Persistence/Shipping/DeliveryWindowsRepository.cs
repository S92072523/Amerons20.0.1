using Dapper;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Shipping
{
    public class DeliveryWindowsRepository : IDeliveryWindowsRepository
    {
        private readonly string _cs;
        public DeliveryWindowsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<DeliveryWindow>> GetAsync()
        {
            const string sql = @"
                SELECT dw.DeliveryWindowId,
                       dw.OrderId,
                       o.OrderNumber,
                       dw.StartAt,
                       dw.EndAt,
                       dw.Type,
                       dw.IsActive
                FROM Shipping.DeliveryWindows dw
                INNER JOIN Sales.Orders o ON o.OrderId = dw.OrderId
                ORDER BY dw.StartAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<DeliveryWindow>(sql);
        }

        public async Task<DeliveryWindow> CreateAsync(DeliveryWindow window)
        {
            const string sql = @"
                INSERT INTO Shipping.DeliveryWindows (DeliveryWindowId, OrderId, StartAt, EndAt, Type, IsActive)
                OUTPUT INSERTED.*
                VALUES (@DeliveryWindowId, @OrderId, @StartAt, @EndAt, @Type, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<DeliveryWindow>(sql, window);
        }

        public async Task<DeliveryWindow?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT DeliveryWindowId, OrderId, StartAt, EndAt, Type, IsActive
                FROM Shipping.DeliveryWindows
                WHERE DeliveryWindowId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<DeliveryWindow>(sql, new { id });
        }

        public async Task<DeliveryWindow?> UpdateAsync(DeliveryWindow window)
        {
            const string sql = @"
                UPDATE Shipping.DeliveryWindows
                SET OrderId = @OrderId,
                    StartAt = @StartAt,
                    EndAt = @EndAt,
                    Type = @Type,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE DeliveryWindowId = @DeliveryWindowId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<DeliveryWindow>(sql, window);
        }
    }
}
