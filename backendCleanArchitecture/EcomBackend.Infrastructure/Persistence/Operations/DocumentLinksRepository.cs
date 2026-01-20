using Dapper;
using EcomBackend.Application.Interfaces.Operations;
using EcomBackend.Domain.Entities.Operations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Operations
{
    public class DocumentLinksRepository : IDocumentLinksRepository
    {
        private readonly string _cs;
        public DocumentLinksRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<DocumentLink>> GetAsync()
        {
            const string sql = @"
                SELECT DocumentLinkId,
                       OwnerType,
                       OwnerId,
                       Kind,
                       Url,
                       IsActive
                FROM Operations.DocumentLinks
                ORDER BY OwnerType, Kind";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<DocumentLink>(sql);
        }

        public async Task<DocumentLink?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT DocumentLinkId, OwnerType, OwnerId, Kind, Url, IsActive
                FROM Operations.DocumentLinks
                WHERE DocumentLinkId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<DocumentLink>(sql, new { id });
        }

        public async Task<DocumentLink> CreateAsync(DocumentLink documentLink)
        {
            const string sql = @"
                INSERT INTO Operations.DocumentLinks (DocumentLinkId, OwnerType, OwnerId, Kind, Url, IsActive)
                OUTPUT INSERTED.*
                VALUES (@DocumentLinkId, @OwnerType, @OwnerId, @Kind, @Url, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<DocumentLink>(sql, documentLink);
        }

        public async Task<DocumentLink?> UpdateAsync(DocumentLink documentLink)
        {
            const string sql = @"
                UPDATE Operations.DocumentLinks
                SET OwnerType = @OwnerType,
                    OwnerId = @OwnerId,
                    Kind = @Kind,
                    Url = @Url,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE DocumentLinkId = @DocumentLinkId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<DocumentLink>(sql, documentLink);
        }
    }
}
