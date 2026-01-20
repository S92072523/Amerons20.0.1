using Dapper;
using EcomBackend.Application.Interfaces.Home;
using EcomBackend.Domain.Entities.Home.SectionSeven;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Home
{
    public class SectionSevenRepository : ISectionSevenRepository
    {
        private readonly string _cs;
        public SectionSevenRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;
        public async Task<IEnumerable<SectionSeven>> GetAsync()
        {
            const string sql = @"SELECT Id, ImageUrl, RowNumber, ColumnNumber, Url 
                                 FROM SectionSeven 
                                 ORDER BY RowNumber, ColumnNumber, Id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<SectionSeven>(sql);
        }
    }
}
