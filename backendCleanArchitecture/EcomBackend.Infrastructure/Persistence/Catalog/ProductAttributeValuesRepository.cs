using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductAttributeValuesRepository : IProductAttributeValuesRepository
    {
        private readonly string _cs;
        public ProductAttributeValuesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductAttributeValue>> GetAsync()
        {
            const string sql = @"
                SELECT pav.ProductAttributeValueId,
                       pav.ProductAttributeDefinitionId,
                       pad.Code AS AttributeCode,
                       pad.Name AS AttributeName,
                       pav.ProductId,
                       p.Name AS ProductName,
                       pav.ProductVariantId,
                       v.Sku AS VariantSku,
                       pav.ValueText,
                       pav.ValueNumber,
                       pav.ValueBit,
                       pav.ValueDate,
                       pav.IsActive
                FROM Catalog.ProductAttributeValues pav
                INNER JOIN Catalog.ProductAttributeDefinitions pad ON pad.ProductAttributeDefinitionId = pav.ProductAttributeDefinitionId
                LEFT JOIN Catalog.Products p ON p.ProductId = pav.ProductId
                LEFT JOIN Catalog.ProductVariants v ON v.ProductVariantId = pav.ProductVariantId
                ORDER BY pad.Name, p.Name, v.Sku";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductAttributeValue>(sql);
        }

        public async Task<ProductAttributeValue> CreateAsync(ProductAttributeValue value)
        {
            const string sql = @"
                INSERT INTO Catalog.ProductAttributeValues (ProductAttributeValueId, ProductAttributeDefinitionId, ProductId, ProductVariantId, ValueText, ValueNumber, ValueBit, ValueDate, IsActive)
                OUTPUT INSERTED.*
                VALUES (@ProductAttributeValueId, @ProductAttributeDefinitionId, @ProductId, @ProductVariantId, @ValueText, @ValueNumber, @ValueBit, @ValueDate, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductAttributeValue>(sql, value);
        }

        public async Task<ProductAttributeValue?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ProductAttributeValueId, ProductAttributeDefinitionId, ProductId, ProductVariantId, ValueText, ValueNumber, ValueBit, ValueDate, IsActive
                FROM Catalog.ProductAttributeValues
                WHERE ProductAttributeValueId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductAttributeValue>(sql, new { id });
        }

        public async Task<ProductAttributeValue?> UpdateAsync(ProductAttributeValue value)
        {
            const string sql = @"
                UPDATE Catalog.ProductAttributeValues
                SET ProductAttributeDefinitionId = @ProductAttributeDefinitionId,
                    ProductId = @ProductId,
                    ProductVariantId = @ProductVariantId,
                    ValueText = @ValueText,
                    ValueNumber = @ValueNumber,
                    ValueBit = @ValueBit,
                    ValueDate = @ValueDate,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ProductAttributeValueId = @ProductAttributeValueId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductAttributeValue>(sql, value);
        }
    }
}
