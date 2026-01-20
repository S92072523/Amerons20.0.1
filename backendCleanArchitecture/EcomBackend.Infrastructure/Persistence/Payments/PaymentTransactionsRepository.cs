using Dapper;
using EcomBackend.Application.Interfaces.Payments;
using EcomBackend.Domain.Entities.Payments;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Payments
{
    public class PaymentTransactionsRepository : IPaymentTransactionsRepository
    {
        private readonly string _cs;
        public PaymentTransactionsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<PaymentTransaction>> GetAsync()
        {
            const string sql = @"
                SELECT pt.PaymentTransactionId,
                       pt.OrderId,
                       o.OrderNumber,
                       ca.Email AS CustomerEmail,
                       CONCAT(ca.FirstName, ' ', ca.LastName) AS CustomerName,
                       pt.Method,
                       pt.Amount,
                       pt.CurrencyCode,
                       pt.Status,
                       pt.ProcessorReference,
                       pt.OccurredAt,
                       pt.IsActive
                FROM Payments.PaymentTransactions pt
                INNER JOIN Sales.Orders o ON o.OrderId = pt.OrderId
                LEFT JOIN Customers.CustomerAccounts ca ON ca.CustomerId = o.CustomerId
                ORDER BY pt.OccurredAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<PaymentTransaction>(sql);
        }

        public async Task<PaymentTransaction> CreateAsync(PaymentTransaction transaction)
        {
            const string sql = @"
                INSERT INTO Payments.PaymentTransactions (PaymentTransactionId, OrderId, Method, Amount, CurrencyCode, Status, ProcessorReference, OccurredAt, IsActive)
                OUTPUT INSERTED.*
                VALUES (@PaymentTransactionId, @OrderId, @Method, @Amount, @CurrencyCode, @Status, @ProcessorReference, GETUTCDATE(), @IsActive)";

            using var conn = new SqlConnection(_cs);
            return await conn.QuerySingleAsync<PaymentTransaction>(sql, transaction);
        }

        public async Task<PaymentTransaction?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT PaymentTransactionId, OrderId, Method, Amount, CurrencyCode, Status, ProcessorReference, OccurredAt, IsActive
                FROM Payments.PaymentTransactions
                WHERE PaymentTransactionId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<PaymentTransaction>(sql, new { id });
        }

        public async Task<PaymentTransaction?> UpdateAsync(PaymentTransaction transaction)
        {
            const string sql = @"
                UPDATE Payments.PaymentTransactions
                SET OrderId = @OrderId,
                    Method = @Method,
                    Amount = @Amount,
                    CurrencyCode = @CurrencyCode,
                    Status = @Status,
                    ProcessorReference = @ProcessorReference,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE PaymentTransactionId = @PaymentTransactionId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<PaymentTransaction>(sql, transaction);
        }
    }
}
