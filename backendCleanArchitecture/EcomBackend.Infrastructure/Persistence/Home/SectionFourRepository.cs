using Dapper;
using EcomBackend.Application.Interfaces.Home;
using EcomBackend.Domain.Entities.Home.SectionFour;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Home
{
    public class SectionFourRepository : ISectionFourRepository
    {
        private readonly string _cs;
        public SectionFourRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;
        public async Task<IEnumerable<SectionFour>> GetAsync()
        {
            const string sql = "SELECT Id, Name, Location, Description, ImageUrl, ButtonText, Tag, CreatedAt, UpdatedAt FROM SectionFour ORDER BY Id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<SectionFour>(sql);
        }
    }
}
