using Dapper;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Shipping
{
    public class ShippingChargeTypesRepository : IShippingChargeTypesRepository
    {
        private readonly string _cs;
        public ShippingChargeTypesRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ShippingChargeType>> GetAsync()
        {
            const string sql = @"
                SELECT ShippingChargeTypeId,
                       Code,
                       Name,
                       Description,
                       IsActive
                FROM Shipping.ShippingChargeTypes
                ORDER BY Code";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ShippingChargeType>(sql);
        }

        public async Task<ShippingChargeType> CreateAsync(ShippingChargeType entity)
        {
            const string sql = @"
                INSERT INTO Shipping.ShippingChargeTypes (ShippingChargeTypeId, Code, Name, Description, IsActive)
                VALUES (@ShippingChargeTypeId, @Code, @Name, @Description, @IsActive)";

            using var conn = new SqlConnection(_cs);
            await conn.ExecuteAsync(sql, entity);
            return entity;
        }

        public async Task<ShippingChargeType?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ShippingChargeTypeId, Code, Name, Description, IsActive
                FROM Shipping.ShippingChargeTypes
                WHERE ShippingChargeTypeId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShippingChargeType>(sql, new { id });
        }

        public async Task<ShippingChargeType?> UpdateAsync(ShippingChargeType entity)
        {
            const string sql = @"
                UPDATE Shipping.ShippingChargeTypes
                SET Code = @Code,
                    Name = @Name,
                    Description = @Description,
                    IsActive = @IsActive
                OUTPUT INSERTED.ShippingChargeTypeId, INSERTED.Code, INSERTED.Name, INSERTED.Description, INSERTED.IsActive
                WHERE ShippingChargeTypeId = @ShippingChargeTypeId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShippingChargeType>(sql, entity);
        }
    }
}
