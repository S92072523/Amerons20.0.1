using Dapper;
using EcomBackend.Application.Interfaces.Home;
using EcomBackend.Domain.Entities.Home.SectionTwo;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Home
{
    public class SectionTwoRepository : ISectionTwoRepository
    {
        private readonly string _cs;
        public SectionTwoRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;
        public async Task<IEnumerable<SectionTwo>> GetAsync()
        {
            const string sql = @"SELECT Id, Name, Url, ImageUrl, Location, Description, Category, RowNumber, ColumnNumber, CreatedAt, UpdatedAt 
                                 FROM SectionTwo 
                                 ORDER BY Category, RowNumber, ColumnNumber, Id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<SectionTwo>(sql);
        }
        public async Task<IEnumerable<string?>> GetCategoriesAsync()
        {
            const string sql = "SELECT DISTINCT Category FROM SectionTwo WHERE Category IS NOT NULL ORDER BY Category";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<string?>(sql);
        }
    }
}
