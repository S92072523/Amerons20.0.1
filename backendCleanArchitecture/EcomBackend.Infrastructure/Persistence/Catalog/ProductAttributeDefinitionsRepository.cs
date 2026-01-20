using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductAttributeDefinitionsRepository : IProductAttributeDefinitionsRepository
    {
        private readonly string _cs;
        public ProductAttributeDefinitionsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductAttributeDefinition>> GetAsync()
        {
            const string sql = @"
                SELECT ProductAttributeDefinitionId,
                       Code,
                       Name,
                       DataType,
                       IsActive
                FROM Catalog.ProductAttributeDefinitions
                ORDER BY Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductAttributeDefinition>(sql);
        }

        public async Task<ProductAttributeDefinition> CreateAsync(ProductAttributeDefinition definition)
        {
            const string sql = @"
                INSERT INTO Catalog.ProductAttributeDefinitions (ProductAttributeDefinitionId, Code, Name, DataType, IsActive)
                OUTPUT INSERTED.*
                VALUES (@ProductAttributeDefinitionId, @Code, @Name, @DataType, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductAttributeDefinition>(sql, definition);
        }

        public async Task<ProductAttributeDefinition?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ProductAttributeDefinitionId, Code, Name, DataType, IsActive
                FROM Catalog.ProductAttributeDefinitions
                WHERE ProductAttributeDefinitionId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductAttributeDefinition>(sql, new { id });
        }

        public async Task<ProductAttributeDefinition?> UpdateAsync(ProductAttributeDefinition definition)
        {
            const string sql = @"
                UPDATE Catalog.ProductAttributeDefinitions
                SET Code = @Code,
                    Name = @Name,
                    DataType = @DataType,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ProductAttributeDefinitionId = @ProductAttributeDefinitionId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductAttributeDefinition>(sql, definition);
        }
    }
}
