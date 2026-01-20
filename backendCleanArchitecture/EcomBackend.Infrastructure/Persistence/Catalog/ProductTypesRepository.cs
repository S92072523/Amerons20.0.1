using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductTypesRepository : IProductTypesRepository
    {
        private readonly string _cs;
        public ProductTypesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductType>> GetAsync()
        {
            const string sql = @"
                SELECT ProductTypeId,
                       Code,
                       Name,
                       Description,
                       IsActive
                FROM Catalog.ProductTypes
                ORDER BY Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductType>(sql);
        }

        public async Task<ProductType> CreateAsync(ProductType productType)
        {
            const string sql = @"
                INSERT INTO Catalog.ProductTypes (ProductTypeId, Code, Name, Description, IsActive)
                OUTPUT INSERTED.ProductTypeId, INSERTED.Code, INSERTED.Name, INSERTED.Description, INSERTED.IsActive
                VALUES (@ProductTypeId, @Code, @Name, @Description, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductType>(sql, productType);
        }

        public async Task<ProductType?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ProductTypeId, Code, Name, Description, IsActive
                FROM Catalog.ProductTypes
                WHERE ProductTypeId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductType>(sql, new { id });
        }

        public async Task<ProductType?> UpdateAsync(ProductType productType)
        {
            const string sql = @"
                UPDATE Catalog.ProductTypes
                SET Code = @Code,
                    Name = @Name,
                    Description = @Description,
                    IsActive = @IsActive
                OUTPUT INSERTED.ProductTypeId, INSERTED.Code, INSERTED.Name, INSERTED.Description, INSERTED.IsActive
                WHERE ProductTypeId = @ProductTypeId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductType>(sql, productType);
        }
    }
}
