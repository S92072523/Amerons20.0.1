using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class DepartmentsRepository : IDepartmentsRepository
    {
        private readonly string _cs;
        public DepartmentsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Department>> GetAsync()
        {
            const string sql = @"
                SELECT DepartmentId,
                       Name,
                       Slug,
                       DisplayOrder,
                       IsActive
                FROM Catalog.Departments
                ORDER BY DisplayOrder, Name";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Department>(sql);
        }

        public async Task<Department> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT DepartmentId, Name, Slug, DisplayOrder, IsActive
                FROM Catalog.Departments
                WHERE DepartmentId = @Id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Department>(sql, new { Id = id });
        }

        public async Task<Guid> CreateAsync(Department department)
        {
            department.DepartmentId = Guid.NewGuid();
            
            const string sql = @"
                INSERT INTO Catalog.Departments (DepartmentId, Name, Slug, DisplayOrder, IsActive)
                VALUES (@DepartmentId, @Name, @Slug, @DisplayOrder, @IsActive)";

            using var conn = new SqlConnection(_cs);
            await conn.ExecuteAsync(sql, department);
            return department.DepartmentId;
        }

        public async Task<bool> UpdateAsync(Department department)
        {
            const string sql = @"
                UPDATE Catalog.Departments
                SET Name = @Name,
                    Slug = @Slug,
                    DisplayOrder = @DisplayOrder,
                    IsActive = @IsActive
                WHERE DepartmentId = @DepartmentId";

            using var conn = new SqlConnection(_cs);
            var affected = await conn.ExecuteAsync(sql, department);
            return affected > 0;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            const string sql = "DELETE FROM Catalog.Departments WHERE DepartmentId = @Id";

            using var conn = new SqlConnection(_cs);
            var affected = await conn.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
    }
}
