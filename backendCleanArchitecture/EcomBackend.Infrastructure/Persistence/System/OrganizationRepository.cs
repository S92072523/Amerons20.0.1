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
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly string _cs;
        public OrganizationRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Organization>> GetAsync()
        {
            const string sql = @"
                SELECT OrganizationId,
                       OrganizationType,
                       LegalName,
                       DisplayName,
                       CountryCode,
                       CreatedAt,
                       UpdatedAt,
                       IsActive
                FROM Core.Organizations
                ORDER BY DisplayName";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Organization>(sql);
        }

        public async Task<Organization?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT OrganizationId,
                       OrganizationType,
                       LegalName,
                       DisplayName,
                       CountryCode,
                       CreatedAt,
                       UpdatedAt,
                       IsActive
                FROM Core.Organizations
                WHERE OrganizationId = @Id";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleOrDefaultAsync<Organization>(sql, new { Id = id });
        }

        public async Task<Organization> CreateAsync(Organization organization)
        {
            const string sql = @"
                INSERT INTO Core.Organizations (OrganizationId, OrganizationType, LegalName, DisplayName, CountryCode, CreatedAt, UpdatedAt, IsActive)
                OUTPUT INSERTED.OrganizationId, INSERTED.OrganizationType, INSERTED.LegalName, INSERTED.DisplayName, INSERTED.CountryCode, INSERTED.CreatedAt, INSERTED.UpdatedAt, INSERTED.IsActive
                VALUES (@OrganizationId, @OrganizationType, @LegalName, @DisplayName, @CountryCode, @CreatedAt, @UpdatedAt, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Organization>(sql, organization);
        }

        public async Task<Organization?> UpdateAsync(Organization organization)
        {
            const string sql = @"
                UPDATE Core.Organizations
                SET OrganizationType = @OrganizationType,
                    LegalName = @LegalName,
                    DisplayName = @DisplayName,
                    CountryCode = @CountryCode,
                    UpdatedAt = @UpdatedAt,
                    IsActive = @IsActive
                OUTPUT INSERTED.OrganizationId, INSERTED.OrganizationType, INSERTED.LegalName, INSERTED.DisplayName, INSERTED.CountryCode, INSERTED.CreatedAt, INSERTED.UpdatedAt, INSERTED.IsActive
                WHERE OrganizationId = @OrganizationId";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleOrDefaultAsync<Organization>(sql, organization);
        }
    }
}
