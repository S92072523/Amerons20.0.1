using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/validators")]
    public class ValidatorsController : ControllerBase
    {
        private readonly IConfiguration _config;

        public ValidatorsController(IConfiguration config)
        {
            _config = config;
        }

        // GET api/validators/exists?resource=organizations&field=displayName&value=Acme
        [HttpGet("exists")]
        public async Task<IActionResult> Exists([FromQuery] string resource, [FromQuery] string field, [FromQuery] string value)
        {
            if (string.IsNullOrWhiteSpace(resource) || string.IsNullOrWhiteSpace(field) || value == null)
                return BadRequest(new { message = "resource, field and value query parameters are required" });

            // whitelist mapping from resource key to fully qualified table name and allowed columns
            var mapping = new Dictionary<string, (string table, string[] allowedColumns, string schema)>(StringComparer.OrdinalIgnoreCase)
            {
                { "organizations", ("Organizations", new[] { "DisplayName", "LegalName", "OrganizationType" }, "Core") },
                { "users", ("Users", new[] { "Email", "GivenName", "FamilyName" }, "Core") },
                { "roles", ("Roles", new[] { "Name" }, "Security") },
                { "permissions", ("Permissions", new[] { "Code" }, "Security") },
                { "product-types", ("ProductTypes", new[] { "Code" }, "Catalog") },
                { "products", ("Products", new[] { "Slug", "Name" }, "Catalog") },
                { "product-variants", ("ProductVariants", new[] { "Sku" }, "Catalog") },
                { "tax-categories", ("TaxCategories", new[] { "Code" }, "Pricing") },
                { "shipping-carriers", ("ShippingCarriers", new[] { "Code" }, "Shipping") },
                { "shipping-charge-types", ("ShippingChargeTypes", new[] { "Code" }, "Shipping") },
                { "gift-cards", ("GiftCards", new[] { "Code" }, "Payments") },
                { "departments", ("Departments", new[] { "Slug" }, "Catalog") },
                { "categories", ("Categories", new[] { "Slug" }, "Catalog") },
                { "collections", ("Collections", new[] { "Slug" }, "Content") },
                { "promotions", ("Promotions", new[] { "Code" }, "Pricing") },
                { "store-locations", ("StoreLocations", new[] { "Code" }, "Stores") },
                { "customer-accounts", ("CustomerAccounts", new[] { "Email" }, "Customers") },
            };

            if (!mapping.TryGetValue(resource, out var entry))
                return BadRequest(new { message = "resource not supported for existence validation" });

            // ensure requested field is allowed for this resource (prevents SQL injection by column name)
            var normalizedField = field.Trim();
            var allowed = false;
            foreach (var c in entry.allowedColumns)
            {
                if (string.Equals(c, normalizedField, StringComparison.OrdinalIgnoreCase))
                {
                    normalizedField = c; // use exact column casing
                    allowed = true;
                    break;
                }
            }

            if (!allowed)
                return BadRequest(new { message = "field not allowed for this resource" });

            var connString = _config.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connString))
                return StatusCode(500, new { message = "Database connection string not configured" });

            try
            {
                using var conn = new SqlConnection(connString);
                await conn.OpenAsync();
                var sql = $"SELECT TOP 1 1 FROM [{entry.schema}].[{entry.table}] WHERE [{normalizedField}] = @val";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@val", value);
                var obj = await cmd.ExecuteScalarAsync();
                var exists = obj != null;
                return Ok(new { exists });
            }
            catch (Exception ex)
            {
                // log minimal error to console for debugging (avoid leaking secrets)
                Console.Error.WriteLine($"Validation query failed: {ex.Message}");
                return StatusCode(500, new { message = "Validation query failed" });
            }
        }
    }
}
