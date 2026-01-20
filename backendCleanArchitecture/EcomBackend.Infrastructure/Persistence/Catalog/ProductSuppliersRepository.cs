using Dapper;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Domain.Entities.Catalog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Catalog
{
    public class ProductSuppliersRepository : IProductSuppliersRepository
    {
        private readonly string _cs;
        public ProductSuppliersRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ProductSupplier>> GetAsync()
        {
            const string sql = @"
                SELECT ps.ProductSupplierId,
                       ps.ProductVariantId,
                       v.Sku AS VariantSku,
                       p.Name AS ProductName,
                       ps.OrganizationId,
                       o.DisplayName AS SupplierName,
                       ps.SupplierSku,
                       ps.CostPrice,
                       ps.MinimumOrderQuantity,
                       ps.LeadTimeDays,
                       ps.IsPreferred,
                       ps.Status,
                       ps.CreatedAt,
                       ps.UpdatedAt,
                       ps.IsActive
                FROM Catalog.ProductSuppliers ps
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = ps.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                INNER JOIN Core.Organizations o ON o.OrganizationId = ps.OrganizationId
                ORDER BY p.Name, v.Sku, o.DisplayName";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ProductSupplier>(sql);
        }

        public async Task<ProductSupplier> CreateAsync(ProductSupplier supplier)
        {
            const string sql = @"
                INSERT INTO Catalog.ProductSuppliers (
                    ProductSupplierId,
                    ProductVariantId,
                    OrganizationId,
                    SupplierSku,
                    CostPrice,
                    MinimumOrderQuantity,
                    LeadTimeDays,
                    IsPreferred,
                    Status,
                    CreatedAt,
                    UpdatedAt,
                    IsActive)
                VALUES (
                    @ProductSupplierId,
                    @ProductVariantId,
                    @OrganizationId,
                    @SupplierSku,
                    @CostPrice,
                    @MinimumOrderQuantity,
                    @LeadTimeDays,
                    @IsPreferred,
                    @Status,
                    @CreatedAt,
                    @UpdatedAt,
                    @IsActive);

                SELECT ps.ProductSupplierId,
                       ps.ProductVariantId,
                       v.Sku AS VariantSku,
                       p.Name AS ProductName,
                       ps.OrganizationId,
                       o.DisplayName AS SupplierName,
                       ps.SupplierSku,
                       ps.CostPrice,
                       ps.MinimumOrderQuantity,
                       ps.LeadTimeDays,
                       ps.IsPreferred,
                       ps.Status,
                       ps.CreatedAt,
                       ps.UpdatedAt,
                       ps.IsActive
                FROM Catalog.ProductSuppliers ps
                INNER JOIN Catalog.ProductVariants v ON v.ProductVariantId = ps.ProductVariantId
                INNER JOIN Catalog.Products p ON p.ProductId = v.ProductId
                INNER JOIN Core.Organizations o ON o.OrganizationId = ps.OrganizationId
                WHERE ps.ProductSupplierId = @ProductSupplierId";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<ProductSupplier>(sql, supplier);
        }

        public async Task<ProductSupplier?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ProductSupplierId, ProductVariantId, OrganizationId, SupplierSku, CostPrice, MinimumOrderQuantity, LeadTimeDays, IsPreferred, Status, CreatedAt, UpdatedAt, IsActive
                FROM Catalog.ProductSuppliers
                WHERE ProductSupplierId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductSupplier>(sql, new { id });
        }

        public async Task<ProductSupplier?> UpdateAsync(ProductSupplier supplier)
        {
            const string sql = @"
                UPDATE Catalog.ProductSuppliers
                SET ProductVariantId = @ProductVariantId,
                    OrganizationId = @OrganizationId,
                    SupplierSku = @SupplierSku,
                    CostPrice = @CostPrice,
                    MinimumOrderQuantity = @MinimumOrderQuantity,
                    LeadTimeDays = @LeadTimeDays,
                    IsPreferred = @IsPreferred,
                    Status = @Status,
                    UpdatedAt = GETUTCDATE(),
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ProductSupplierId = @ProductSupplierId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ProductSupplier>(sql, supplier);
        }
    }
}
