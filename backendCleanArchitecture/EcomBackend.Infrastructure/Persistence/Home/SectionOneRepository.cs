using Dapper;
using EcomBackend.Application.Interfaces.Home;
using EcomBackend.Domain.Entities.Home.SectionOne;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Home
{
    public class SectionOneRepository : ISectionOneRepository
    {
        private readonly string _cs;
        public SectionOneRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;
        public async Task<IEnumerable<SectionOne>> GetAsync()
        {
            const string sql = @"SELECT Id, ImageUrl, RowNumber, ColumnNumber, Url, CreatedAt, UpdatedAt 
                                 FROM SectionOne 
                                 ORDER BY RowNumber, ColumnNumber, Id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<SectionOne>(sql);
        }
    }
}
