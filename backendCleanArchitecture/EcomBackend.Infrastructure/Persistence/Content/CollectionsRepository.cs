using Dapper;
using EcomBackend.Application.Interfaces.Content;
using EcomBackend.Domain.Entities.Content;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Content
{
    public class CollectionsRepository : ICollectionsRepository
    {
        private readonly string _cs;
        public CollectionsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Collection>> GetAsync()
        {
            const string sql = @"
                SELECT CollectionId,
                       Slug,
                       Name,
                       Description,
                       CreatedAt,
                       IsActive
                FROM Content.Collections
                ORDER BY CreatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Collection>(sql);
        }

        public async Task<Collection> CreateAsync(Collection collection)
        {
            const string sql = @"
                INSERT INTO Content.Collections (CollectionId, Slug, Name, Description, CreatedAt, IsActive)
                OUTPUT INSERTED.CollectionId, INSERTED.Slug, INSERTED.Name, INSERTED.Description, INSERTED.CreatedAt, INSERTED.IsActive
                VALUES (@CollectionId, @Slug, @Name, @Description, @CreatedAt, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Collection>(sql, collection);
        }

        public async Task<Collection?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT CollectionId, Slug, Name, Description, CreatedAt, IsActive
                FROM Content.Collections
                WHERE CollectionId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Collection>(sql, new { id });
        }

        public async Task<Collection?> UpdateAsync(Collection collection)
        {
            const string sql = @"
                UPDATE Content.Collections
                SET Slug = @Slug,
                    Name = @Name,
                    Description = @Description,
                    IsActive = @IsActive
                OUTPUT INSERTED.CollectionId, INSERTED.Slug, INSERTED.Name, INSERTED.Description, INSERTED.CreatedAt, INSERTED.IsActive
                WHERE CollectionId = @CollectionId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Collection>(sql, collection);
        }
    }
}
