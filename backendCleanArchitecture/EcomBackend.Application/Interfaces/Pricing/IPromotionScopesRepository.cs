using EcomBackend.Domain.Entities.Pricing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Pricing
{
    public interface IPromotionScopesRepository
    {
        Task<IEnumerable<PromotionScope>> GetAsync();
        Task<PromotionScope?> GetByIdAsync(Guid id);
        Task<PromotionScope> CreateAsync(PromotionScope scope);
        Task<PromotionScope?> UpdateAsync(PromotionScope scope);
    }
}
