using Dapper;
using EcomBackend.Application.Interfaces.Sales;
using EcomBackend.Domain.Entities.Sales;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Sales
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly string _cs;
        public OrdersRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<Order>> GetAsync()
        {
            const string sql = @"
                SELECT o.OrderId,
                       o.OrderNumber,
                       o.CustomerId,
                       ca.Email AS CustomerEmail,
                       CONCAT(ca.FirstName, ' ', ca.LastName) AS CustomerName,
                       o.BillingAddressId,
                       o.ShippingAddressId,
                       o.CurrencyCode,
                       o.SubtotalAmount,
                       o.ShippingAmount,
                       o.TaxAmount,
                       o.DiscountAmount,
                       o.IsActive,
                       o.TotalAmount,
                       o.Channel,
                       o.FulfillmentType,
                       o.Status,
                       latest.Status AS LatestStatus,
                       o.PlacedAt,
                       o.UpdatedAt
                FROM Sales.Orders o
                LEFT JOIN Customers.CustomerAccounts ca ON ca.CustomerId = o.CustomerId
                OUTER APPLY (
                    SELECT TOP 1 osh.Status
                    FROM Sales.OrderStatusHistory osh
                    WHERE osh.OrderId = o.OrderId
                    ORDER BY osh.SequenceNumber DESC
                ) latest
                ORDER BY o.PlacedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Order>(sql);
        }

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            const string sql = "SELECT * FROM Sales.Orders WHERE OrderId = @id";
            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Order>(sql, new { id });
        }

        public async Task<IEnumerable<Order>> FindByEmailAndPostalAsync(string email, string postalCode)
        {
            const string sql = @"
                SELECT o.OrderId,
                       o.OrderNumber,
                       o.CustomerId,
                       ca.Email AS CustomerEmail,
                       CONCAT(ca.FirstName, ' ', ca.LastName) AS CustomerName,
                       o.BillingAddressId,
                       o.ShippingAddressId,
                       o.CurrencyCode,
                       o.SubtotalAmount,
                       o.ShippingAmount,
                       o.TaxAmount,
                       o.DiscountAmount,
                       o.IsActive,
                       o.TotalAmount,
                       o.Channel,
                       o.FulfillmentType,
                       o.Status,
                       latest.Status AS LatestStatus,
                       o.PlacedAt,
                       o.UpdatedAt
                FROM Sales.Orders o
                LEFT JOIN Customers.CustomerAccounts ca ON ca.CustomerId = o.CustomerId
                LEFT JOIN Customers.CustomerAddresses addr ON addr.AddressId = o.ShippingAddressId
                OUTER APPLY (
                    SELECT TOP 1 osh.Status
                    FROM Sales.OrderStatusHistory osh
                    WHERE osh.OrderId = o.OrderId
                    ORDER BY osh.SequenceNumber DESC
                ) latest
                WHERE LOWER(ca.Email) = LOWER(@email)
                  AND addr.PostalCode = @postalCode
                ORDER BY o.PlacedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<Order>(sql, new { email, postalCode });
        }

        public async Task<Order> CreateAsync(Order order)
        {
            const string sql = @"
                INSERT INTO Sales.Orders (OrderId, OrderNumber, CustomerId, BillingAddressId, ShippingAddressId, CurrencyCode, SubtotalAmount, ShippingAmount, TaxAmount, DiscountAmount, IsActive, TotalAmount, Channel, FulfillmentType, Status, PlacedAt, UpdatedAt)
                OUTPUT INSERTED.OrderId, INSERTED.OrderNumber, INSERTED.CustomerId, INSERTED.BillingAddressId, INSERTED.ShippingAddressId, INSERTED.CurrencyCode, INSERTED.SubtotalAmount, INSERTED.ShippingAmount, INSERTED.TaxAmount, INSERTED.DiscountAmount, INSERTED.IsActive, INSERTED.TotalAmount, INSERTED.Channel, INSERTED.FulfillmentType, INSERTED.Status, INSERTED.PlacedAt, INSERTED.UpdatedAt
                VALUES (@OrderId, @OrderNumber, @CustomerId, @BillingAddressId, @ShippingAddressId, @CurrencyCode, @SubtotalAmount, @ShippingAmount, @TaxAmount, @DiscountAmount, @IsActive, @TotalAmount, @Channel, @FulfillmentType, @Status, @PlacedAt, @UpdatedAt)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<Order>(sql, order);
        }

        public async Task<Order?> UpdateAsync(Order order)
        {
            const string sql = @"
                UPDATE Sales.Orders
                SET OrderNumber = @OrderNumber,
                    CustomerId = @CustomerId,
                    BillingAddressId = @BillingAddressId,
                    ShippingAddressId = @ShippingAddressId,
                    CurrencyCode = @CurrencyCode,
                    SubtotalAmount = @SubtotalAmount,
                    ShippingAmount = @ShippingAmount,
                    TaxAmount = @TaxAmount,
                    DiscountAmount = @DiscountAmount,
                    IsActive = @IsActive,
                    TotalAmount = @TotalAmount,
                    Channel = @Channel,
                    FulfillmentType = @FulfillmentType,
                    Status = @Status,
                    UpdatedAt = GETUTCDATE()
                OUTPUT INSERTED.*
                WHERE OrderId = @OrderId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<Order>(sql, order);
        }
    }
}
