using Dapper;
using EcomBackend.Application.Interfaces.Home;
using EcomBackend.Domain.Entities.Home.SectionFive;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Home
{
    public class SectionFiveRepository : ISectionFiveRepository
    {
        private readonly string _cs;
        public SectionFiveRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;
        public async Task<IEnumerable<SectionFive>> GetAsync()
        {
            const string sql = "SELECT Id, ImageUrl, Heading, Description, CreatedAt, UpdatedAt FROM SectionFive ORDER BY Id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<SectionFive>(sql);
        }
    }
}
