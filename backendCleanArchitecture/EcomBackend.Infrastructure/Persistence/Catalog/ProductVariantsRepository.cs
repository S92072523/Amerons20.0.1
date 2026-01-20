using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductVariantsRepository : IProductVariantsRepository
    {
        private readonly string _cs;
        public ProductVariantsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductVariant>> GetAsync()
        {
            const string sql = @"
                SELECT v.ProductVariantId,
                       v.ProductId,
                       p.Name AS ProductName,
                       v.Sku,
                       v.Barcode,
                       v.ColorName,
                       v.ColorHex,
                       v.FinishOptions,
                       v.OptionJson,
                       v.WidthIn,
                       v.DepthIn,
                       v.HeightIn,
                       v.WeightLb,
                       v.MadeToOrder,
                       v.LeadTimeDays,
                       v.Status,
                       v.CreatedAt,
                       v.UpdatedAt,
                       v.IsActive
                FROM Catalog.ProductVariants v
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                ORDER BY p.Name, v.Sku";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductVariant>(sql);
        }

        public async Task<ProductVariant> CreateAsync(ProductVariant productVariant)
        {
            const string sql = @"
                INSERT INTO Catalog.ProductVariants (ProductVariantId, ProductId, Sku, Barcode, ColorName, ColorHex, FinishOptions, OptionJson, WidthIn, DepthIn, HeightIn, WeightLb, MadeToOrder, LeadTimeDays, Status, CreatedAt, UpdatedAt, IsActive)
                OUTPUT INSERTED.ProductVariantId, INSERTED.ProductId, INSERTED.Sku, INSERTED.Barcode, INSERTED.ColorName, INSERTED.ColorHex, INSERTED.Status, INSERTED.MadeToOrder, INSERTED.LeadTimeDays, INSERTED.CreatedAt, INSERTED.UpdatedAt, INSERTED.IsActive
                VALUES (@ProductVariantId, @ProductId, @Sku, @Barcode, @ColorName, @ColorHex, @FinishOptions, @OptionJson, @WidthIn, @DepthIn, @HeightIn, @WeightLb, @MadeToOrder, @LeadTimeDays, @Status, @CreatedAt, @UpdatedAt, @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductVariant>(sql, productVariant);
        }

        public async Task<ProductVariant?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ProductVariantId, ProductId, Sku, Barcode, ColorName, ColorHex, FinishOptions, OptionJson, WidthIn, DepthIn, HeightIn, WeightLb, MadeToOrder, LeadTimeDays, Status, CreatedAt, UpdatedAt, IsActive
                FROM Catalog.ProductVariants
                WHERE ProductVariantId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductVariant>(sql, new { id });
        }

        public async Task<ProductVariant?> GetFirstByProductIdAsync(Guid productId)
        {
            const string sql = @"
                SELECT TOP 1 ProductVariantId, ProductId, Sku, Barcode, ColorName, ColorHex, FinishOptions, OptionJson, WidthIn, DepthIn, HeightIn, WeightLb, MadeToOrder, LeadTimeDays, Status, CreatedAt, UpdatedAt, IsActive
                FROM Catalog.ProductVariants
                WHERE ProductId = @productId AND IsActive = 1
                ORDER BY CreatedAt";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductVariant>(sql, new { productId });
        }

        public async Task<ProductVariant?> UpdateAsync(ProductVariant productVariant)
        {
            const string sql = @"
                UPDATE Catalog.ProductVariants
                SET ProductId = @ProductId,
                    Sku = @Sku,
                    Barcode = @Barcode,
                    ColorName = @ColorName,
                    ColorHex = @ColorHex,
                    FinishOptions = @FinishOptions,
                    OptionJson = @OptionJson,
                    WidthIn = @WidthIn,
                    DepthIn = @DepthIn,
                    HeightIn = @HeightIn,
                    WeightLb = @WeightLb,
                    MadeToOrder = @MadeToOrder,
                    LeadTimeDays = @LeadTimeDays,
                    Status = @Status,
                    UpdatedAt = GETUTCDATE(),
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ProductVariantId = @ProductVariantId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductVariant>(sql, productVariant);
        }
    }
}
