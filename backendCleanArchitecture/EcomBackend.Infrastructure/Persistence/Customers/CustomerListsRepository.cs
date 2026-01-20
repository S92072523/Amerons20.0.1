using Dapper;
using EcomBackend.Application.Interfaces.Customers;
using EcomBackend.Domain.Entities.Customers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Customers
{
    public class CustomerListsRepository : ICustomerListsRepository
    {
        private readonly string _cs;
        public CustomerListsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<CustomerList>> GetAsync()
        {
            const string sql = @"
                SELECT l.ListId,
                       l.CustomerId,
                       c.FirstName + ' ' + c.LastName AS CustomerName,
                       l.ListType,
                       l.Name,
                       l.CreatedAt,
                       l.IsActive
                FROM Customers.CustomerLists l
                LEFT JOIN Customers.CustomerAccounts c ON c.CustomerId = l.CustomerId
                ORDER BY l.CreatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<CustomerList>(sql);
        }

        public async Task<CustomerList> CreateAsync(CustomerList customerList)
        {
            const string sql = @"
                INSERT INTO Customers.CustomerLists (ListId, CustomerId, ListType, Name, IsActive)
                OUTPUT INSERTED.ListId, INSERTED.CustomerId, INSERTED.ListType, INSERTED.Name, INSERTED.CreatedAt, INSERTED.IsActive
                VALUES (@ListId, @CustomerId, @ListType, @Name, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<CustomerList>(sql, customerList);
        }

        public async Task<CustomerList?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ListId, CustomerId, ListType, Name, CreatedAt, IsActive
                FROM Customers.CustomerLists
                WHERE ListId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerList>(sql, new { id });
        }

        public async Task<IEnumerable<CustomerList>> GetByCustomerIdAsync(Guid customerId)
        {
            const string sql = @"
                SELECT ListId, CustomerId, ListType, Name, CreatedAt, IsActive
                FROM Customers.CustomerLists
                WHERE CustomerId = @customerId AND IsActive = 1
                ORDER BY CreatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<CustomerList>(sql, new { customerId });
        }

        public async Task<CustomerList?> UpdateAsync(CustomerList customerList)
        {
            const string sql = @"
                UPDATE Customers.CustomerLists
                SET CustomerId = @CustomerId,
                    ListType = @ListType,
                    Name = @Name,
                    IsActive = @IsActive
                OUTPUT INSERTED.ListId, INSERTED.CustomerId, INSERTED.ListType, INSERTED.Name, INSERTED.CreatedAt, INSERTED.IsActive
                WHERE ListId = @ListId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerList>(sql, customerList);
        }
    }
}
