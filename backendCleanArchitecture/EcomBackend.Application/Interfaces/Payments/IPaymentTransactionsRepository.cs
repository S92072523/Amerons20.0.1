using EcomBackend.Domain.Entities.Payments;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Payments
{
    public interface IPaymentTransactionsRepository
    {
        Task<IEnumerable<PaymentTransaction>> GetAsync();
        Task<PaymentTransaction?> GetByIdAsync(Guid id);
        Task<PaymentTransaction> CreateAsync(PaymentTransaction transaction);
        Task<PaymentTransaction?> UpdateAsync(PaymentTransaction transaction);
    }
}
