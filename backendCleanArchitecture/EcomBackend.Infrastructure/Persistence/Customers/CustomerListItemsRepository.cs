using Dapper;
using EcomBackend.Application.Interfaces.Customers;
using EcomBackend.Domain.Entities.Customers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Customers
{
    public class CustomerListItemsRepository : ICustomerListItemsRepository
    {
        private readonly string _cs;
        public CustomerListItemsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<CustomerListItem>> GetAsync()
        {
            const string sql = @"
          SELECT i.ListId,
              i.ProductVariantId,
              l.Name AS ListName,
              pv.Sku AS VariantSku,
              p.Name AS ProductName,
              i.Quantity,
              i.Note,
              i.IsActive
          FROM Customers.CustomerListItems i
          LEFT JOIN Customers.CustomerLists l ON l.ListId = i.ListId
          LEFT JOIN Catalog.ProductVariants pv ON pv.ProductVariantId = i.ProductVariantId
          LEFT JOIN Catalog.Products p ON p.ProductId = pv.ProductId
          ORDER BY l.Name, p.Name, pv.Sku";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<CustomerListItem>(sql);
        }

        public async Task<CustomerListItem> CreateAsync(CustomerListItem customerListItem)
        {
            const string sql = @"
                INSERT INTO Customers.CustomerListItems (ListId, ProductVariantId, Quantity, Note, IsActive)
                OUTPUT INSERTED.ListId, INSERTED.ProductVariantId, INSERTED.Quantity, INSERTED.Note, INSERTED.IsActive
                VALUES (@ListId, @ProductVariantId, @Quantity, @Note, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<CustomerListItem>(sql, customerListItem);
        }

        public async Task<CustomerListItem?> GetByIdAsync(Guid listId, Guid productVariantId)
        {
            const string sql = @"
                SELECT ListId, ProductVariantId, Quantity, Note, IsActive
                FROM Customers.CustomerListItems
                WHERE ListId = @listId AND ProductVariantId = @productVariantId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerListItem>(sql, new { listId, productVariantId });
        }

        public async Task<IEnumerable<CustomerListItem>> GetByListIdAsync(Guid listId)
        {
            const string sql = @"
                SELECT i.ListId,
                       i.ProductVariantId,
                       l.Name AS ListName,
                       pv.Sku AS VariantSku,
                       p.Name AS ProductName,
                       i.Quantity,
                       i.Note,
                       i.IsActive,
                       p.ProductId,
                       pm.Url AS ImageUrl,
                       pv.Price AS UnitPrice
                FROM Customers.CustomerListItems i
                LEFT JOIN Customers.CustomerLists l ON l.ListId = i.ListId
                LEFT JOIN Catalog.ProductVariants pv ON pv.ProductVariantId = i.ProductVariantId
                LEFT JOIN Catalog.Products p ON p.ProductId = pv.ProductId
                OUTER APPLY (
                    SELECT TOP 1 Url
                    FROM Catalog.ProductMedia pm
                    WHERE (pm.ProductVariantId = pv.ProductVariantId)
                       OR (pm.ProductVariantId IS NULL AND pm.ProductId = p.ProductId)
                    ORDER BY pm.SortOrder
                ) pm
                WHERE i.ListId = @listId AND i.IsActive = 1
                ORDER BY p.Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<CustomerListItem>(sql, new { listId });
        }

        public async Task<CustomerListItem?> UpdateAsync(CustomerListItem customerListItem)
        {
            const string sql = @"
                UPDATE Customers.CustomerListItems
                SET Quantity = @Quantity,
                    Note = @Note,
                    IsActive = @IsActive
                OUTPUT INSERTED.ListId, INSERTED.ProductVariantId, INSERTED.Quantity, INSERTED.Note, INSERTED.IsActive
                WHERE ListId = @ListId AND ProductVariantId = @ProductVariantId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerListItem>(sql, customerListItem);
        }
    }
}
