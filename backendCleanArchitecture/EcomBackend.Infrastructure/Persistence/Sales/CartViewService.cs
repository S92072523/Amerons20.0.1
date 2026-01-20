using Dapper;
using EcomBackend.Application.DTOs.Sales;
using EcomBackend.Application.Interfaces.Sales;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Sales
{
    public class CartViewService : ICartViewService
    {
        private readonly string _cs;

        private const string CartLinesSql = @"
SELECT
    c.CartId,
    c.CurrencyCode,
    c.UpdatedAt,
    ca.Email AS CustomerEmail,
    ca.FirstName AS CustomerGivenName,
    ca.LastName AS CustomerFamilyName,
    ci.LineNumber,
    ci.ProductVariantId,
    ci.Quantity,
    ci.UnitPrice,
    ci.UnitPrice * ci.Quantity AS LineTotal,
    ci.ConfigurationJson,
    pv.Sku,
    pv.ColorName,
    pv.OptionJson,
    pv.LeadTimeDays,
    pv.Status AS ProductStatus,
    p.Name AS ProductName,
    media.Url AS ImageUrl,
    stock.AvailableQuantity
FROM Sales.Carts c
JOIN Sales.CartItems ci ON ci.CartId = c.CartId
LEFT JOIN Customers.CustomerAccounts ca ON ca.CustomerId = c.CustomerId
LEFT JOIN Catalog.ProductVariants pv ON pv.ProductVariantId = ci.ProductVariantId
LEFT JOIN Catalog.Products p ON p.ProductId = pv.ProductId
OUTER APPLY (
    SELECT TOP 1 Url
    FROM Catalog.ProductMedia pm
    WHERE (pm.ProductVariantId = pv.ProductVariantId)
       OR (pm.ProductVariantId IS NULL AND pm.ProductId = p.ProductId)
    ORDER BY pm.SortOrder
) media
OUTER APPLY (
    SELECT CAST(SUM(OnHandQuantity - ReservedQuantity) AS INT) AS AvailableQuantity
    FROM Inventory.StockItems si
    WHERE si.ProductVariantId = ci.ProductVariantId
) stock
WHERE c.CartId = @cartId
  AND ci.IsActive = 1
ORDER BY ci.LineNumber;";

        public CartViewService(IConfiguration cfg)
        {
            _cs = cfg.GetConnectionString("DefaultConnection")!;
        }

        public async Task<CartViewDto?> GetCartAsync(Guid? cartId = null, string? sessionId = null)
        {
            await using var conn = new SqlConnection(_cs);
            var resolvedCartId = await ResolveCartIdAsync(conn, cartId, sessionId);
            if (!resolvedCartId.HasValue)
            {
                return null;
            }

            var rows = (await conn.QueryAsync<CartLineRecord>(CartLinesSql, new { cartId = resolvedCartId })).ToList();
            if (rows.Count == 0)
            {
                return null;
            }

            var first = rows[0];
            var items = rows.Select(MapItem).ToList();

            return new CartViewDto
            {
                CartId = resolvedCartId.Value,
                CurrencyCode = first.CurrencyCode ?? "USD",
                CustomerEmail = first.CustomerEmail,
                CustomerName = BuildCustomerName(first),
                UpdatedAt = first.UpdatedAt,
                Items = items,
                TotalQuantity = items.Sum(i => i.Quantity),
                Subtotal = items.Sum(i => i.LineTotal)
            };
        }

        private static string? BuildCustomerName(CartLineRecord row)
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(row.CustomerGivenName)) parts.Add(row.CustomerGivenName.Trim());
            if (!string.IsNullOrWhiteSpace(row.CustomerFamilyName)) parts.Add(row.CustomerFamilyName.Trim());
            return parts.Count == 0 ? null : string.Join(" ", parts);
        }

        private static CartItemDetailDto MapItem(CartLineRecord row)
        {
            return new CartItemDetailDto
            {
                CartId = row.CartId,
                LineNumber = row.LineNumber,
                ProductVariantId = row.ProductVariantId,
                ProductName = string.IsNullOrWhiteSpace(row.ProductName) ? (row.Sku ?? "Cart item") : row.ProductName,
                Sku = row.Sku ?? string.Empty,
                ColorName = row.ColorName,
                Size = ExtractValueFromJson(row.ConfigurationJson, "size"),
                StatusLabel = BuildStatusLabel(row),
                Quantity = row.Quantity,
                UnitPrice = row.UnitPrice,
                LineTotal = row.LineTotal == 0 ? row.UnitPrice * row.Quantity : row.LineTotal,
                ImageUrl = row.ImageUrl,
                OptionSummary = BuildOptionSummary(row.ConfigurationJson, row.OptionJson)
            };
        }

        private static string BuildStatusLabel(CartLineRecord row)
        {
            if (row.AvailableQuantity.HasValue)
            {
                if (row.AvailableQuantity.Value > 5)
                {
                    return "In Stock";
                }

                if (row.AvailableQuantity.Value > 0)
                {
                    return $"Only {row.AvailableQuantity.Value} left";
                }

                if (row.AvailableQuantity.Value == 0)
                {
                    return "Out of Stock";
                }
            }

            if (row.LeadTimeDays.HasValue && row.LeadTimeDays.Value > 0)
            {
                return row.LeadTimeDays.Value <= 7
                    ? "Ships within 1 week"
                    : $"Ships in {row.LeadTimeDays.Value} days";
            }

            return string.IsNullOrWhiteSpace(row.ProductStatus)
                ? "Available Soon"
                : row.ProductStatus.Replace('_', ' ');
        }

        private static string? BuildOptionSummary(string? configurationJson, string? optionJson)
        {
            var entries = new List<string>();
            AppendJsonPairs(entries, configurationJson);
            if (entries.Count < 3)
            {
                AppendJsonPairs(entries, optionJson);
            }

            return entries.Count == 0 ? null : string.Join(" • ", entries.Take(3));
        }

        private static void AppendJsonPairs(ICollection<string> entries, string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return;

            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != JsonValueKind.Object) return;

                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    var value = prop.Value.ValueKind switch
                    {
                        JsonValueKind.String => prop.Value.GetString(),
                        JsonValueKind.Number => prop.Value.GetRawText(),
                        JsonValueKind.True => "Yes",
                        JsonValueKind.False => "No",
                        _ => null
                    };

                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        entries.Add($"{prop.Name}: {value}");
                    }
                }
            }
            catch
            {
                // Ignore malformed JSON and keep going.
            }
        }

        private static string? ExtractValueFromJson(string? json, string property)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;

            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                    doc.RootElement.TryGetProperty(property, out var node) &&
                    node.ValueKind == JsonValueKind.String)
                {
                    return node.GetString();
                }
            }
            catch
            {
                // swallow
            }

            return null;
        }

        private static async Task<Guid?> ResolveCartIdAsync(SqlConnection conn, Guid? cartId, string? sessionId)
        {
            if (cartId.HasValue)
            {
                return cartId;
            }

            if (!string.IsNullOrWhiteSpace(sessionId))
            {
                var sessionMatch = await conn.QueryFirstOrDefaultAsync<Guid?>(@"
                    SELECT TOP 1 CartId
                    FROM Sales.Carts
                    WHERE SessionId = @sessionId
                    ORDER BY UpdatedAt DESC", new { sessionId });

                if (sessionMatch.HasValue)
                {
                    return sessionMatch;
                }
            }

            // Safety: do NOT return a random/other user's cart when no identifiers are provided.
            // Previously this method would return the most recently-updated active cart as a
            // fallback which caused anonymous visitors to see seeded or other users' carts.
            // Returning null here forces callers to explicitly provide a cartId or sessionId.
            return null;
        }

        private sealed class CartLineRecord
        {
            public Guid CartId { get; set; }
            public string CurrencyCode { get; set; } = "USD";
            public DateTime UpdatedAt { get; set; }
            public string? CustomerEmail { get; set; }
            public string? CustomerGivenName { get; set; }
            public string? CustomerFamilyName { get; set; }
            public int LineNumber { get; set; }
            public Guid ProductVariantId { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal { get; set; }
            public string? ConfigurationJson { get; set; }
            public string? Sku { get; set; }
            public string? ColorName { get; set; }
            public string? OptionJson { get; set; }
            public int? LeadTimeDays { get; set; }
            public string? ProductStatus { get; set; }
            public string? ProductName { get; set; }
            public string? ImageUrl { get; set; }
            public int? AvailableQuantity { get; set; }
        }
    }
}
