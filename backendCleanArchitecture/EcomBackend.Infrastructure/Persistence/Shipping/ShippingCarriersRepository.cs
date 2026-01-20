using Dapper;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Shipping
{
    public class ShippingCarriersRepository : IShippingCarriersRepository
    {
        private readonly string _cs;
        public ShippingCarriersRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ShippingCarrier>> GetAsync()
        {
            const string sql = @"
                SELECT ShippingCarrierId,
                       Code,
                       Name,
                       IsActive
                FROM Shipping.ShippingCarriers
                ORDER BY Code";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ShippingCarrier>(sql);
        }

        public async Task<ShippingCarrier> CreateAsync(ShippingCarrier shippingCarrier)
        {
            const string sql = @"
                INSERT INTO Shipping.ShippingCarriers (ShippingCarrierId, Code, Name, IsActive)
                OUTPUT INSERTED.ShippingCarrierId, INSERTED.Code, INSERTED.Name, INSERTED.IsActive
                VALUES (@ShippingCarrierId, @Code, @Name, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ShippingCarrier>(sql, shippingCarrier);
        }

        public async Task<ShippingCarrier?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ShippingCarrierId, Code, Name, IsActive
                FROM Shipping.ShippingCarriers
                WHERE ShippingCarrierId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShippingCarrier>(sql, new { id });
        }

        public async Task<ShippingCarrier?> UpdateAsync(ShippingCarrier shippingCarrier)
        {
            const string sql = @"
                UPDATE Shipping.ShippingCarriers
                SET Code = @Code,
                    Name = @Name,
                    IsActive = @IsActive
                OUTPUT INSERTED.ShippingCarrierId, INSERTED.Code, INSERTED.Name, INSERTED.IsActive
                WHERE ShippingCarrierId = @ShippingCarrierId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShippingCarrier>(sql, shippingCarrier);
        }
    }
}
