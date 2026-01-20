using EcomBackend.Domain.Entities.Pricing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Pricing
{
    public interface IPromotionsRepository
    {
        Task<IEnumerable<Promotion>> GetAsync();
        Task<Promotion?> GetByIdAsync(Guid id);
        Task<Promotion> CreateAsync(Promotion promotion);
        Task<Promotion?> UpdateAsync(Promotion promotion);
    }
}
