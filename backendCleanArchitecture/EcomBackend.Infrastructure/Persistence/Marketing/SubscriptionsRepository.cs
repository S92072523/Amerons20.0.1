using Dapper;
using EcomBackend.Application.Interfaces.Marketing;
using EcomBackend.Domain.Entities.Marketing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Marketing
{
    public class SubscriptionsRepository : ISubscriptionsRepository
    {
        private readonly string _cs;
        public SubscriptionsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Subscription>> GetAsync()
        {
            const string sql = @"
                SELECT s.CustomerId AS SubscriptionId,
                       s.CustomerId,
                       ca.Email,
                       ca.FirstName,
                       ca.LastName,
                       ca.PhoneE164,
                       s.Channel,
                       s.Status,
                       ca.UpdatedAt,
                       s.IsActive
                FROM Marketing.Subscriptions s
                INNER JOIN Customers.CustomerAccounts ca ON ca.CustomerId = s.CustomerId
                ORDER BY ca.UpdatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Subscription>(sql);
        }

        public async Task<Subscription> CreateAsync(Subscription subscription)
        {
            const string sql = @"
                INSERT INTO Marketing.Subscriptions (CustomerId, Channel, Status, IsActive)
                VALUES (@CustomerId, @Channel, @Status, @IsActive);
                SELECT @CustomerId AS SubscriptionId, @CustomerId AS CustomerId,
                       @Channel AS Channel, @Status AS Status, @IsActive AS IsActive";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Subscription>(sql, subscription);
        }

        public async Task<Subscription?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT CustomerId AS SubscriptionId, CustomerId, Channel, Status, IsActive
                FROM Marketing.Subscriptions
                WHERE CustomerId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Subscription>(sql, new { id });
        }

        public async Task<Subscription?> UpdateAsync(Subscription subscription)
        {
            const string sql = @"
                UPDATE Marketing.Subscriptions
                SET Channel = @Channel,
                    Status = @Status,
                    IsActive = @IsActive
                OUTPUT INSERTED.CustomerId AS SubscriptionId, INSERTED.CustomerId, INSERTED.Channel, INSERTED.Status, INSERTED.IsActive
                WHERE CustomerId = @CustomerId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Subscription>(sql, subscription);
        }
    }
}
