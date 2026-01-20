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
    public class CustomerAccountsRepository : ICustomerAccountsRepository
    {
        private readonly string _cs;
        public CustomerAccountsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<CustomerAccount>> GetAsync()
        {
            const string sql = @"
                SELECT c.CustomerId,
                       c.Email,
                       c.PhoneE164,
                       c.FirstName,
                       c.LastName,
                       c.DefaultAddressId,
                       a.Line1 AS DefaultAddress,
                       c.LoyaltyTier,
                       c.Points,
                       c.MarketingOptIn,
                       c.IsBusiness,
                       c.BusinessName,
                       c.TaxRegistrationNumber,
                       c.CreatedAt,
                       c.UpdatedAt,
                       c.IsActive
                FROM Customers.CustomerAccounts c
                LEFT JOIN Customers.CustomerAddresses a ON c.DefaultAddressId = a.AddressId
                ORDER BY c.Email";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<CustomerAccount>(sql);
        }

        public async Task<CustomerAccount?> GetByIdAsync(Guid id)
        {
            const string sql = "SELECT * FROM Customers.CustomerAccounts WHERE CustomerId = @id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerAccount>(sql, new { id });
        }

        public async Task<CustomerAccount?> GetByEmailAsync(string email)
        {
            const string sql = "SELECT * FROM Customers.CustomerAccounts WHERE Email = @email";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerAccount>(sql, new { email });
        }

        public async Task<CustomerAccount> CreateAsync(CustomerAccount customerAccount)
        {
            const string sql = @"
                INSERT INTO Customers.CustomerAccounts (
                    CustomerId, Email, PhoneE164, FirstName, LastName, DefaultAddressId, LoyaltyTier, Points, MarketingOptIn, IsBusiness, BusinessName, TaxRegistrationNumber, CreatedAt, UpdatedAt, IsActive,
                    PasswordHash, PasswordSalt, PasswordHashAlgorithm, EmailVerified, GoogleSubjectId, FacebookUserId, LastLoginAt, FailedLoginCount, LockoutUntil)
                OUTPUT INSERTED.CustomerId, INSERTED.Email, INSERTED.PhoneE164, INSERTED.FirstName, INSERTED.LastName, INSERTED.DefaultAddressId, INSERTED.LoyaltyTier, INSERTED.Points, INSERTED.MarketingOptIn, INSERTED.IsBusiness, INSERTED.BusinessName, INSERTED.TaxRegistrationNumber, INSERTED.CreatedAt, INSERTED.UpdatedAt, INSERTED.IsActive,
                       INSERTED.PasswordHash, INSERTED.PasswordSalt, INSERTED.PasswordHashAlgorithm, INSERTED.EmailVerified, INSERTED.GoogleSubjectId, INSERTED.FacebookUserId, INSERTED.LastLoginAt, INSERTED.FailedLoginCount, INSERTED.LockoutUntil
                VALUES (@CustomerId, @Email, @PhoneE164, @FirstName, @LastName, @DefaultAddressId, @LoyaltyTier, @Points, @MarketingOptIn, @IsBusiness, @BusinessName, @TaxRegistrationNumber, @CreatedAt, @UpdatedAt, @IsActive,
                        @PasswordHash, @PasswordSalt, @PasswordHashAlgorithm, @EmailVerified, @GoogleSubjectId, @FacebookUserId, @LastLoginAt, @FailedLoginCount, @LockoutUntil)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<CustomerAccount>(sql, customerAccount);
        }

        public async Task<CustomerAccount?> UpdateAsync(CustomerAccount customerAccount)
        {
            const string sql = @"
                UPDATE Customers.CustomerAccounts
                SET Email = @Email,
                    PhoneE164 = @PhoneE164,
                    FirstName = @FirstName,
                    LastName = @LastName,
                    DefaultAddressId = @DefaultAddressId,
                    LoyaltyTier = @LoyaltyTier,
                    Points = @Points,
                    MarketingOptIn = @MarketingOptIn,
                    IsBusiness = @IsBusiness,
                    BusinessName = @BusinessName,
                    TaxRegistrationNumber = @TaxRegistrationNumber,
                    PasswordHash = @PasswordHash,
                    PasswordSalt = @PasswordSalt,
                    PasswordHashAlgorithm = @PasswordHashAlgorithm,
                    EmailVerified = @EmailVerified,
                    GoogleSubjectId = @GoogleSubjectId,
                    FacebookUserId = @FacebookUserId,
                    LastLoginAt = @LastLoginAt,
                    FailedLoginCount = @FailedLoginCount,
                    LockoutUntil = @LockoutUntil,
                    UpdatedAt = GETUTCDATE(),
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE CustomerId = @CustomerId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CustomerAccount>(sql, customerAccount);
        }
    }
}
