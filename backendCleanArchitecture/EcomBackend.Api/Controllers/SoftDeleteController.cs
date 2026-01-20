using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/soft-delete")]
    public class SoftDeleteController : ControllerBase
    {
        private readonly string _cs;
        private readonly Dictionary<string, (string Table, string IdColumn, bool AllowPermanent)> _map;

        public SoftDeleteController(IConfiguration cfg)
        {
            _cs = cfg.GetConnectionString("DefaultConnection")!;

            // Allowlist mapping: resource -> (schema.table, id column, allow permanent delete)
            _map = new Dictionary<string, (string, string, bool)>(StringComparer.OrdinalIgnoreCase)
            {
                { "products", ("Catalog.Products", "ProductId", true) },
                { "product-variants", ("Catalog.ProductVariants", "ProductVariantId", true) },
                { "categories", ("Catalog.Categories", "CategoryId", true) },
                { "departments", ("Catalog.Departments", "DepartmentId", true) },
                { "product-types", ("Catalog.ProductTypes", "ProductTypeId", true) },
                { "product-tags", ("Catalog.ProductTags", "ProductTagId", true) },
                { "product-bundles", ("Catalog.ProductBundles", "ProductBundleId", true) },
                { "product-bundle-items", ("Catalog.ProductBundleItems", "ProductBundleItemId", true) },
                { "product-suppliers", ("Catalog.ProductSuppliers", "ProductSupplierId", true) },
                { "product-media", ("Catalog.ProductMedia", "ProductMediaId", true) },
                { "product-attribute-definitions", ("Catalog.ProductAttributeDefinitions", "ProductAttributeDefinitionId", true) },
                { "product-attribute-values", ("Catalog.ProductAttributeValues", "ProductAttributeValueId", true) },
                { "product-categories", ("Catalog.ProductCategories", "ProductCategoryId", true) },
                { "product-category-placements", ("Catalog.ProductCategories", "ProductCategoryPlacementId", true) },
                { "collections", ("Content.Collections", "CollectionId", true) },
                { "collection-products", ("Content.CollectionProducts", "CollectionProductId", true) },
                { "price-lists", ("Pricing.PriceLists", "PriceListId", true) },
                { "price-list-items", ("Pricing.PriceListItems", "PriceListItemId", true) },
                { "tax-categories", ("Pricing.TaxCategories", "TaxCategoryId", true) },
                { "promotions", ("Pricing.Promotions", "PromotionId", true) },
                { "promotion-scopes", ("Pricing.PromotionScopes", "PromotionScopeId", true) },
                { "warehouses", ("Inventory.Warehouses", "WarehouseId", true) },
                { "store-locations", ("Stores.StoreLocations", "StoreLocationId", true) },
                { "store-hours", ("Stores.StoreHours", "StoreLocationId", true) },
                { "users", ("Core.Users", "UserId", true) },
                { "organizations", ("Core.Organizations", "OrganizationId", true) },
                { "roles", ("Security.Roles", "RoleId", true) },
                { "permissions", ("Security.Permissions", "PermissionId", true) },
                { "customers", ("Customers.CustomerAccounts", "CustomerId", true) },
                { "customer-accounts", ("Customers.CustomerAccounts", "CustomerId", true) },
                { "customer-addresses", ("Customers.CustomerAddresses", "AddressId", true) },
                { "customer-lists", ("Customers.CustomerLists", "ListId", true) },
                { "customer-list-items", ("Customers.CustomerListItems", "ListItemId", true) },
                { "orders", ("Sales.Orders", "OrderId", false) },
                { "carts", ("Sales.Carts", "CartId", true) },
                { "cart-items", ("Sales.CartItems", "CartItemId", true) },
                { "shipments", ("Shipping.Shipments", "ShipmentId", true) },
                { "shipment-items", ("Shipping.ShipmentItems", "ShipmentItemId", true) },
                { "payments", ("Payments.PaymentTransactions", "PaymentTransactionId", false) },
                // Add more mappings as needed. Safe default: only resources present here are allowed.
            };
        }

        [HttpPost("{resource}/{id}")]
        public async Task<IActionResult> SoftDelete(string resource, string id)
        {
            if (!_map.TryGetValue(resource, out var entry)) return NotFound(new { message = "Resource not supported for soft-delete" });

            using var conn = new SqlConnection(_cs);
            var sql = $"UPDATE {entry.Table} SET IsActive = 0 WHERE {entry.IdColumn} = @Id";
            var rows = await conn.ExecuteAsync(sql, new { Id = id });
            if (rows == 0) return NotFound();
            return Ok(new { message = "Deactivated" });
        }

        [HttpPost("{resource}/{id}/restore")]
        public async Task<IActionResult> Restore(string resource, string id)
        {
            if (!_map.TryGetValue(resource, out var entry)) return NotFound(new { message = "Resource not supported for restore" });

            using var conn = new SqlConnection(_cs);
            var sql = $"UPDATE {entry.Table} SET IsActive = 1 WHERE {entry.IdColumn} = @Id";
            var rows = await conn.ExecuteAsync(sql, new { Id = id });
            if (rows == 0) return NotFound();
            return Ok(new { message = "Restored" });
        }

        [HttpDelete("{resource}/{id}")]
        public async Task<IActionResult> Delete(string resource, string id)
        {
            if (!_map.TryGetValue(resource, out var entry)) return NotFound(new { message = "Resource not supported for delete" });
            if (!entry.AllowPermanent) return BadRequest(new { message = "Permanent delete not allowed for this resource" });

            using var conn = new SqlConnection(_cs);
            // Ensure the row is already inactive before permanent delete
            var checkSql = $"SELECT IsActive FROM {entry.Table} WHERE {entry.IdColumn} = @Id";
            var isActive = await conn.QuerySingleOrDefaultAsync<int?>(checkSql, new { Id = id });
            if (isActive == null) return NotFound();
            if (isActive == 1) return BadRequest(new { message = "Item must be deactivated before permanent delete" });

            var delSql = $"DELETE FROM {entry.Table} WHERE {entry.IdColumn} = @Id";
            var rows = await conn.ExecuteAsync(delSql, new { Id = id });
            if (rows == 0) return NotFound();
            return Ok(new { message = "Permanently deleted" });
        }
    }
}
