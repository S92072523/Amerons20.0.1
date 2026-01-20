using Dapper;
using EcomBackend.Application.Interfaces.Returns;
using EcomBackend.Domain.Entities.Returns;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Returns
{
    public class WarrantiesRepository : IWarrantiesRepository
    {
        private readonly string _cs;
        public WarrantiesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Warranty>> GetAsync()
        {
            const string sql = @"
                SELECT w.WarrantyId,
                       w.OrderId,
                       w.OrderLineNumber,
                       w.TermMonths,
                  w.StartedAt,
                  w.IsActive,
                       o.OrderNumber,
                       ca.Email AS CustomerEmail,
                       CONCAT(ca.FirstName, ' ', ca.LastName) AS CustomerName
                FROM Returns.Warranties w
                INNER JOIN Sales.Orders o ON o.OrderId = w.OrderId
                LEFT JOIN Customers.CustomerAccounts ca ON ca.CustomerId = o.CustomerId
                ORDER BY w.StartedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Warranty>(sql);
        }

        public async Task<Warranty> CreateAsync(Warranty warranty)
        {
            const string sql = @"
                INSERT INTO Returns.Warranties (WarrantyId, OrderId, OrderLineNumber, TermMonths, StartedAt, IsActive)
                OUTPUT INSERTED.*
                VALUES (@WarrantyId, @OrderId, @OrderLineNumber, @TermMonths, @StartedAt, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Warranty>(sql, warranty);
        }

        public async Task<Warranty?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT WarrantyId, OrderId, OrderLineNumber, TermMonths, StartedAt, IsActive
                FROM Returns.Warranties
                WHERE WarrantyId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Warranty>(sql, new { id });
        }

        public async Task<Warranty?> UpdateAsync(Warranty warranty)
        {
            const string sql = @"
                UPDATE Returns.Warranties
                SET OrderId = @OrderId,
                    OrderLineNumber = @OrderLineNumber,
                    TermMonths = @TermMonths,
                    StartedAt = @StartedAt,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE WarrantyId = @WarrantyId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Warranty>(sql, warranty);
        }
    }
}
