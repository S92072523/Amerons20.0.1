using Dapper;
using EcomBackend.Application.Interfaces.System;
using EcomBackend.Domain.Entities.Core;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.System
{
    public class UsersRepository : IUsersRepository
    {
        private readonly string _cs;
        public UsersRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<User>> GetAsync()
        {
            const string sql = @"
                SELECT u.UserId,
                       u.OrganizationId,
                       o.DisplayName AS OrganizationName,
                       u.Email,
                       u.PhonePrimaryE164,
                       u.PhoneSecondaryE164,
                       u.GivenName,
                       u.FamilyName,
                       u.CreatedAt,
                       u.UpdatedAt,
                       u.IsActive
                FROM Core.Users u
                LEFT JOIN Core.Organizations o ON o.OrganizationId = u.OrganizationId
                ORDER BY u.Email";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<User>(sql);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT u.UserId,
                       u.OrganizationId,
                       u.Email,
                       u.PhonePrimaryE164,
                       u.PhoneSecondaryE164,
                       u.GivenName,
                       u.FamilyName,
                       u.CreatedAt,
                       u.UpdatedAt,
                       u.IsActive
                FROM Core.Users u
                WHERE u.UserId = @Id";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleOrDefaultAsync<User>(sql, new { Id = id });
        }

        public async Task<User> CreateAsync(User user)
        {
            const string sql = @"
                INSERT INTO Core.Users (UserId, OrganizationId, Email, PhonePrimaryE164, PhoneSecondaryE164, GivenName, FamilyName, CreatedAt, UpdatedAt, IsActive)
                OUTPUT INSERTED.UserId, INSERTED.OrganizationId, INSERTED.Email, INSERTED.PhonePrimaryE164, INSERTED.PhoneSecondaryE164, INSERTED.GivenName, INSERTED.FamilyName, INSERTED.CreatedAt, INSERTED.UpdatedAt, INSERTED.IsActive
                VALUES (@UserId, @OrganizationId, @Email, @PhonePrimaryE164, @PhoneSecondaryE164, @GivenName, @FamilyName, @CreatedAt, @UpdatedAt, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<User>(sql, user);
        }

        public async Task<User?> UpdateAsync(User user)
        {
            const string sql = @"
                UPDATE Core.Users
                SET OrganizationId = @OrganizationId,
                    Email = @Email,
                    PhonePrimaryE164 = @PhonePrimaryE164,
                    PhoneSecondaryE164 = @PhoneSecondaryE164,
                    GivenName = @GivenName,
                    FamilyName = @FamilyName,
                    UpdatedAt = @UpdatedAt,
                    IsActive = @IsActive
                OUTPUT INSERTED.UserId, INSERTED.OrganizationId, INSERTED.Email, INSERTED.PhonePrimaryE164, INSERTED.PhoneSecondaryE164, INSERTED.GivenName, INSERTED.FamilyName, INSERTED.CreatedAt, INSERTED.UpdatedAt, INSERTED.IsActive
                WHERE UserId = @UserId";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleOrDefaultAsync<User>(sql, user);
        }
    }
}
