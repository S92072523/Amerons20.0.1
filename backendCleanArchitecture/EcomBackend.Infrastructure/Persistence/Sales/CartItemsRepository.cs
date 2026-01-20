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
    public class CartItemsRepository : ICartItemsRepository
    {
        private readonly string _cs;
        public CartItemsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<CartItem>> GetAsync()
        {
            const string sql = @"
                SELECT CartId, LineNumber, ProductVariantId, Quantity, UnitPrice, ConfigurationJson, IsActive
                FROM Sales.CartItems
                ORDER BY CartId, LineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<CartItem>(sql);
        }

        public async Task<CartItem?> GetByIdAsync(Guid cartId, int lineNumber)
        {
            const string sql = "SELECT * FROM Sales.CartItems WHERE CartId = @cartId AND LineNumber = @lineNumber";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CartItem>(sql, new { cartId, lineNumber });
        }

        public async Task<CartItem> CreateAsync(CartItem item)
        {
            const string sql = @"
                INSERT INTO Sales.CartItems (CartId, LineNumber, ProductVariantId, Quantity, UnitPrice, ConfigurationJson, IsActive)
                OUTPUT INSERTED.CartId, INSERTED.LineNumber, INSERTED.ProductVariantId, INSERTED.Quantity, INSERTED.UnitPrice, INSERTED.ConfigurationJson, INSERTED.IsActive
                VALUES (@CartId, @LineNumber, @ProductVariantId, @Quantity, @UnitPrice, @ConfigurationJson, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<CartItem>(sql, item);
        }

        public async Task<CartItem?> UpdateAsync(CartItem item)
        {
            const string sql = @"
                UPDATE Sales.CartItems
                SET ProductVariantId = @ProductVariantId,
                    Quantity = @Quantity,
                    UnitPrice = @UnitPrice,
                    ConfigurationJson = @ConfigurationJson,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE CartId = @CartId AND LineNumber = @LineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CartItem>(sql, item);
        }

        public async Task<IEnumerable<CartItem>> GetByCartIdAsync(Guid cartId)
        {
            const string sql = @"
                SELECT CartId, LineNumber, ProductVariantId, Quantity, UnitPrice, ConfigurationJson, IsActive
                FROM Sales.CartItems
                WHERE CartId = @cartId AND IsActive = 1
                ORDER BY LineNumber";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<CartItem>(sql, new { cartId });
        }
    }
}
