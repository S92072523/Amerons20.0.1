using Dapper;
using EcomBackend.Application.Interfaces.Home;
using EcomBackend.Domain.Entities.Home.SectionSix;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Home
{
    public class SectionSixRepository : ISectionSixRepository
    {
        private readonly string _cs;
        public SectionSixRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;
        public async Task<IEnumerable<SectionSix>> GetAsync()
        {
            const string sql = "SELECT Id, ImageUrl, Title, Url, CreatedAt, UpdatedAt FROM SectionSix ORDER BY Id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<SectionSix>(sql);
        }
    }
}
