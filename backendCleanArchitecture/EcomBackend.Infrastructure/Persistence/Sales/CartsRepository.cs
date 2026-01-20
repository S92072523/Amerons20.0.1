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
    public class CartsRepository : ICartsRepository
    {
        private readonly string _cs;
        public CartsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Cart>> GetAsync()
        {
            const string sql = @"
                SELECT c.CartId,
                       c.CustomerId,
                       ca.Email AS CustomerEmail,
                       CONCAT(ca.FirstName, ' ', ca.LastName) AS CustomerName,
                       c.SessionId,
              c.CurrencyCode,
              c.IsActive,
              c.CreatedAt,
              c.UpdatedAt
                FROM Sales.Carts c
                LEFT JOIN Customers.CustomerAccounts ca ON ca.CustomerId = c.CustomerId
                ORDER BY c.UpdatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Cart>(sql);
        }

        public async Task<Cart?> GetByIdAsync(Guid id)
        {
            const string sql = "SELECT * FROM Sales.Carts WHERE CartId = @id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Cart>(sql, new { id });
        }

        public async Task<Cart> CreateAsync(Cart cart)
        {
            const string sql = @"
                INSERT INTO Sales.Carts (CartId, CustomerId, SessionId, CurrencyCode, IsActive, CreatedAt, UpdatedAt)
                OUTPUT INSERTED.*
                VALUES (@CartId, @CustomerId, @SessionId, @CurrencyCode, @IsActive, GETUTCDATE(), GETUTCDATE())";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Cart>(sql, cart);
        }

        public async Task<Cart?> UpdateAsync(Cart cart)
        {
            const string sql = @"
                UPDATE Sales.Carts
                SET CustomerId = @CustomerId,
                    SessionId = @SessionId,
                    CurrencyCode = @CurrencyCode,
                    IsActive = @IsActive,
                    UpdatedAt = GETUTCDATE()
                OUTPUT INSERTED.*
                WHERE CartId = @CartId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Cart>(sql, cart);
        }

        public async Task<Cart?> GetByCustomerIdAsync(Guid customerId)
        {
            const string sql = @"
                SELECT * FROM Sales.Carts 
                WHERE CustomerId = @customerId AND IsActive = 1 
                ORDER BY UpdatedAt DESC";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Cart>(sql, new { customerId });
        }

        public async Task<Cart?> GetBySessionIdAsync(string sessionId)
        {
            const string sql = @"
                SELECT * FROM Sales.Carts 
                WHERE SessionId = @sessionId AND IsActive = 1 
                ORDER BY UpdatedAt DESC";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Cart>(sql, new { sessionId });
        }
    }
}
