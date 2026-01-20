using EcomBackend.Domain.Entities.Pricing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Pricing
{
    public interface ITaxCategoriesRepository
    {
        Task<IEnumerable<TaxCategory>> GetAsync();
        Task<TaxCategory?> GetByIdAsync(Guid id);
        Task<TaxCategory> CreateAsync(TaxCategory taxCategory);
        Task<TaxCategory?> UpdateAsync(TaxCategory taxCategory);
    }
}
