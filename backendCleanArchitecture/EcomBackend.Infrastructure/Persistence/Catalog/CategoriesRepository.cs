using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class CategoriesRepository : ICategoriesRepository
    {
        private readonly string _cs;
        public CategoriesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Category>> GetAsync()
        {
            const string sql = @"
                SELECT c.CategoryId,
                       c.DepartmentId,
                      c.Title,
                       d.Name AS DepartmentName,
                       c.ParentCategoryId,
                       c.Name,
                       c.Slug,
                       c.DisplayOrder,
                       c.IsActive
                FROM Catalog.Categories c
                INNER JOIN Catalog.Departments d ON d.DepartmentId = c.DepartmentId
                ORDER BY d.Name, c.DisplayOrder, c.Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Category>(sql);
        }

        public async Task<Category?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT c.CategoryId,
                       c.DepartmentId,
                      c.Title,
                       c.ParentCategoryId,
                       c.Name,
                       c.Slug,
                       c.DisplayOrder,
                       c.IsActive
                FROM Catalog.Categories c
                WHERE c.CategoryId = @Id";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleOrDefaultAsync<Category>(sql, new { Id = id });
        }

        public async Task<Category> CreateAsync(Category category)
        {
            const string sql = @"
                INSERT INTO Catalog.Categories (CategoryId, DepartmentId, Title, ParentCategoryId, Name, Slug, DisplayOrder, IsActive)
                OUTPUT INSERTED.CategoryId, INSERTED.DepartmentId, INSERTED.Title, INSERTED.ParentCategoryId, INSERTED.Name, INSERTED.Slug, INSERTED.DisplayOrder, INSERTED.IsActive
                VALUES (@CategoryId, @DepartmentId, @Title, @ParentCategoryId, @Name, @Slug, @DisplayOrder, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Category>(sql, category);
        }

        public async Task<Category?> UpdateAsync(Category category)
        {
            const string sql = @"
                UPDATE Catalog.Categories
                SET DepartmentId = @DepartmentId,
                    Title = @Title,
                    ParentCategoryId = @ParentCategoryId,
                    Name = @Name,
                    Slug = @Slug,
                    DisplayOrder = @DisplayOrder,
                    IsActive = @IsActive
                OUTPUT INSERTED.CategoryId, INSERTED.DepartmentId, INSERTED.Title, INSERTED.ParentCategoryId, INSERTED.Name, INSERTED.Slug, INSERTED.DisplayOrder, INSERTED.IsActive
                WHERE CategoryId = @CategoryId";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleOrDefaultAsync<Category>(sql, category);
        }

        public async Task SetCategoryActiveCascadeAsync(Guid categoryId, bool isActive)
        {
            using var conn = new SqlConnection(_cs);
            await conn.ExecuteAsync(
                "Catalog.SetCategoryActive_Cascade",
                new { CategoryId = categoryId, IsActive = isActive ? 1 : 0 },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
