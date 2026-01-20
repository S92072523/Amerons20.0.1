using Dapper;
using EcomBackend.Application.Interfaces.Pricing;
using EcomBackend.Domain.Entities.Pricing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Pricing
{
    public class TaxCategoriesRepository : ITaxCategoriesRepository
    {
        private readonly string _cs;
        public TaxCategoriesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<TaxCategory>> GetAsync()
        {
            const string sql = @"
                SELECT TaxCategoryId,
                       Code,
                       Description,
                       IsActive
                FROM Pricing.TaxCategories
                ORDER BY Code";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<TaxCategory>(sql);
        }

        public async Task<TaxCategory> CreateAsync(TaxCategory taxCategory)
        {
            const string sql = @"
                INSERT INTO Pricing.TaxCategories (TaxCategoryId, Code, Description, IsActive)
                OUTPUT INSERTED.TaxCategoryId, INSERTED.Code, INSERTED.Description, INSERTED.IsActive
                VALUES (@TaxCategoryId, @Code, @Description, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<TaxCategory>(sql, taxCategory);
        }

        public async Task<TaxCategory?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT TaxCategoryId, Code, Description, IsActive
                FROM Pricing.TaxCategories
                WHERE TaxCategoryId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<TaxCategory>(sql, new { id });
        }

        public async Task<TaxCategory?> UpdateAsync(TaxCategory taxCategory)
        {
            const string sql = @"
                UPDATE Pricing.TaxCategories
                SET Code = @Code,
                    Description = @Description,
                    IsActive = @IsActive
                OUTPUT INSERTED.TaxCategoryId, INSERTED.Code, INSERTED.Description, INSERTED.IsActive
                WHERE TaxCategoryId = @TaxCategoryId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<TaxCategory>(sql, taxCategory);
        }
    }
}
