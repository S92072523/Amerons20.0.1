using Dapper;
using EcomBackend.Application.Interfaces.Content;
using EcomBackend.Domain.Entities.Content;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Content
{
    public class CollectionProductsRepository : ICollectionProductsRepository
    {
        private readonly string _cs;
        public CollectionProductsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<CollectionProduct>> GetAsync()
        {
            const string sql = @"
                SELECT cp.CollectionId,
                       c.Name AS CollectionName,
                       cp.ProductId,
                       p.Name AS ProductName,
                       CONCAT(CONVERT(varchar(36), cp.CollectionId), '-', CONVERT(varchar(36), cp.ProductId)) AS CollectionProductId,
                       cp.SortOrder,
                       cp.IsActive
                FROM Content.CollectionProducts cp
                INNER JOIN Content.Collections c ON c.CollectionId = cp.CollectionId
                INNER JOIN Catalog.Products p ON p.ProductId = cp.ProductId
                ORDER BY c.Name, cp.SortOrder, p.Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<CollectionProduct>(sql);
        }

        public async Task<CollectionProduct> CreateAsync(CollectionProduct collectionProduct)
        {
            const string sql = @"
                INSERT INTO Content.CollectionProducts (CollectionId, ProductId, SortOrder, IsActive)
                VALUES (@CollectionId, @ProductId, @SortOrder, @IsActive);
                SELECT CONCAT(CONVERT(varchar(36), @CollectionId), '-', CONVERT(varchar(36), @ProductId)) AS CollectionProductId,
                       @CollectionId AS CollectionId, @ProductId AS ProductId, @SortOrder AS SortOrder, @IsActive AS IsActive";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<CollectionProduct>(sql, collectionProduct);
        }

        public async Task<CollectionProduct?> GetByIdAsync(Guid collectionId, Guid productId)
        {
            const string sql = @"
                SELECT CollectionId, ProductId, SortOrder, IsActive
                FROM Content.CollectionProducts
                WHERE CollectionId = @collectionId AND ProductId = @productId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CollectionProduct>(sql, new { collectionId, productId });
        }

        public async Task<CollectionProduct?> UpdateAsync(CollectionProduct collectionProduct)
        {
            const string sql = @"
                UPDATE Content.CollectionProducts
                SET SortOrder = @SortOrder,
                    IsActive = @IsActive
                OUTPUT INSERTED.CollectionId, INSERTED.ProductId, INSERTED.SortOrder, INSERTED.IsActive
                WHERE CollectionId = @CollectionId AND ProductId = @ProductId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<CollectionProduct>(sql, collectionProduct);
        }
    }
}
