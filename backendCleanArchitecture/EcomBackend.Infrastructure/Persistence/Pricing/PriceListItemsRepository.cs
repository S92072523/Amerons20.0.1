using Dapper;
using EcomBackend.Application.Interfaces.Pricing;
using EcomBackend.Domain.Entities.Pricing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Pricing
{
    public class PriceListItemsRepository : IPriceListItemsRepository
    {
        private readonly string _cs;
        public PriceListItemsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<PriceListItem>> GetAsync()
        {
            const string sql = @"
                SELECT pli.PriceListId,
                       pli.ProductVariantId,
                       pli.UnitPrice,
                       pli.CompareAtPrice,
                       pl.Name AS PriceListName,
                       pl.CurrencyCode,
                       p.Name AS ProductName,
                       v.Sku AS VariantSku,
                       pli.IsActive
                FROM Pricing.PriceListItems pli
                INNER JOIN Pricing.PriceLists pl ON pl.PriceListId = pli.PriceListId
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = pli.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                ORDER BY pl.Name, v.Sku";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<PriceListItem>(sql);
        }

        public async Task<PriceListItem> CreateAsync(PriceListItem item)
        {
            const string sql = @"
                INSERT INTO Pricing.PriceListItems (PriceListId, ProductVariantId, UnitPrice, CompareAtPrice, IsActive)
                VALUES (@PriceListId, @ProductVariantId, @UnitPrice, @CompareAtPrice, @IsActive);
                SELECT @PriceListId AS PriceListId, @ProductVariantId AS ProductVariantId, @UnitPrice AS UnitPrice,
                       @CompareAtPrice AS CompareAtPrice, @IsActive AS IsActive";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<PriceListItem>(sql, item);
        }

        public async Task<PriceListItem?> GetByIdAsync(Guid priceListId, Guid productVariantId)
        {
            const string sql = @"
                SELECT PriceListId, ProductVariantId, UnitPrice, CompareAtPrice, IsActive
                FROM Pricing.PriceListItems
                WHERE PriceListId = @priceListId AND ProductVariantId = @productVariantId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<PriceListItem>(sql, new { priceListId, productVariantId });
        }

        public async Task<PriceListItem?> UpdateAsync(PriceListItem item)
        {
            const string sql = @"
                UPDATE Pricing.PriceListItems
                SET UnitPrice = @UnitPrice,
                    CompareAtPrice = @CompareAtPrice,
                    IsActive = @IsActive
                OUTPUT INSERTED.PriceListId, INSERTED.ProductVariantId, INSERTED.UnitPrice, INSERTED.CompareAtPrice, INSERTED.IsActive
                WHERE PriceListId = @PriceListId AND ProductVariantId = @ProductVariantId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<PriceListItem>(sql, item);
        }
    }
}
