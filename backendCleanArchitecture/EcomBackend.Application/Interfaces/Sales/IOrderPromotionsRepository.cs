using EcomBackend.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Sales
{
    public interface IOrderPromotionsRepository
    {
        Task<IEnumerable<OrderPromotion>> GetAsync();
        Task<OrderPromotion?> GetByIdAsync(Guid orderId, Guid promotionId);
        Task<OrderPromotion> CreateAsync(OrderPromotion item);
        Task<OrderPromotion?> UpdateAsync(OrderPromotion item);
    }
}
