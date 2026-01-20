using Dapper;
using EcomBackend.Application.Interfaces.Home;
using EcomBackend.Domain.Entities.Home.SectionThree;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Home
{
    public class SectionThreeRepository : ISectionThreeRepository
    {
        private readonly string _cs;
        public SectionThreeRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;
        public async Task<IEnumerable<SectionThree>> GetAsync()
        {
            const string sql = @"SELECT Id, ImageUrl, Url, RowNumber, ColumnNumber, CreatedAt, UpdatedAt 
                                 FROM SectionThree 
                                 ORDER BY RowNumber, ColumnNumber, Id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<SectionThree>(sql);
        }
    }
}
