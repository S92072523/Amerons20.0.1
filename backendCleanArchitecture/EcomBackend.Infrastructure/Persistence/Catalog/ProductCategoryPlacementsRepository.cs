using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductCategoryPlacementsRepository : IProductCategoryPlacementsRepository
    {
        private readonly string _cs;
        public ProductCategoryPlacementsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductCategoryPlacement>> GetAsync()
        {
            const string sql = @"
                SELECT pc.ProductId,
                       p.Name AS ProductName,
                       pc.CategoryId,
                       c.Name AS CategoryName,
                       c.DepartmentId,
                       d.Name AS DepartmentName,
                       pc.IsPrimary,
                       pc.RowNumber,
                       pc.ColumnNumber,
                       pc.DisplayOrder,
                       pc.IsActive
                FROM Catalog.ProductCategories pc
                INNER JOIN Catalog.Products p ON p.ProductId = pc.ProductId
                INNER JOIN Catalog.Categories c ON c.CategoryId = pc.CategoryId
                INNER JOIN Catalog.Departments d ON d.DepartmentId = c.DepartmentId
                ORDER BY d.Name, c.Name, p.Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductCategoryPlacement>(sql);
        }

        public async Task<ProductCategoryPlacement> CreateAsync(ProductCategoryPlacement placement)
        {
            const string sql = @"
                INSERT INTO Catalog.ProductCategories (ProductId, CategoryId, IsPrimary, RowNumber, ColumnNumber, DisplayOrder, IsActive)
                VALUES (@ProductId, @CategoryId, @IsPrimary, @RowNumber, @ColumnNumber, @DisplayOrder, @IsActive);
                SELECT @ProductId AS ProductId, @CategoryId AS CategoryId, @IsPrimary AS IsPrimary,
                       @RowNumber AS RowNumber, @ColumnNumber AS ColumnNumber, @DisplayOrder AS DisplayOrder, @IsActive AS IsActive";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductCategoryPlacement>(sql, placement);
        }

        public async Task<ProductCategoryPlacement?> GetByIdAsync(Guid productId, Guid categoryId)
        {
            const string sql = @"
                SELECT ProductId, CategoryId, IsPrimary, RowNumber, ColumnNumber, DisplayOrder, IsActive
                FROM Catalog.ProductCategories
                WHERE ProductId = @productId AND CategoryId = @categoryId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductCategoryPlacement>(sql, new { productId, categoryId });
        }

        public async Task<ProductCategoryPlacement?> UpdateAsync(ProductCategoryPlacement placement)
        {
            const string sql = @"
                UPDATE Catalog.ProductCategories
                SET IsPrimary = @IsPrimary,
                    RowNumber = @RowNumber,
                    ColumnNumber = @ColumnNumber,
                    DisplayOrder = @DisplayOrder,
                    IsActive = @IsActive
                OUTPUT INSERTED.ProductId, INSERTED.CategoryId, INSERTED.IsPrimary, INSERTED.RowNumber, INSERTED.ColumnNumber, INSERTED.DisplayOrder, INSERTED.IsActive
                WHERE ProductId = @ProductId AND CategoryId = @CategoryId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductCategoryPlacement>(sql, placement);
        }
    }
}
