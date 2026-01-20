using Dapper;
using EcomBackend.Application.Interfaces.Customers;
using EcomBackend.Domain.Entities.Customers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Customers
{
    public class CustomerAddressesRepository : ICustomerAddressesRepository
    {
        private readonly string _cs;
        public CustomerAddressesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<CustomerAddress>> GetAsync()
        {
            const string sql = @"
                SELECT ca.AddressId,
                       ca.CustomerId,
                       c.FirstName + ' ' + c.LastName AS CustomerName,
                       ca.Line1,
                       ca.Line2,
                       ca.City,
                       ca.Region,
                       ca.PostalCode,
                       ca.CountryCode,
                       ca.IsBusiness,
                       ca.IsActive
                FROM Customers.CustomerAddresses ca
                LEFT JOIN Customers.CustomerAccounts c ON c.CustomerId = ca.CustomerId
                ORDER BY ca.AddressId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<CustomerAddress>(sql);
        }

        public async Task<CustomerAddress?> GetByIdAsync(Guid id)
        {
            const string sql = "SELECT * FROM Customers.CustomerAddresses WHERE AddressId = @id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerAddress>(sql, new { id });
        }

        public async Task<CustomerAddress> CreateAsync(CustomerAddress customerAddress)
        {
            const string sql = @"
                INSERT INTO Customers.CustomerAddresses (AddressId, CustomerId, Line1, Line2, City, Region, PostalCode, CountryCode, IsBusiness, IsActive)
                OUTPUT INSERTED.*
                VALUES (@AddressId, @CustomerId, @Line1, @Line2, @City, @Region, @PostalCode, @CountryCode, @IsBusiness, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<CustomerAddress>(sql, customerAddress);
        }

        public async Task<CustomerAddress?> UpdateAsync(CustomerAddress customerAddress)
        {
            const string sql = @"
                UPDATE Customers.CustomerAddresses
                SET CustomerId = @CustomerId,
                    Line1 = @Line1,
                    Line2 = @Line2,
                    City = @City,
                    Region = @Region,
                    PostalCode = @PostalCode,
                    CountryCode = @CountryCode,
                    IsBusiness = @IsBusiness,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE AddressId = @AddressId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerAddress>(sql, customerAddress);
        }
    }
}
