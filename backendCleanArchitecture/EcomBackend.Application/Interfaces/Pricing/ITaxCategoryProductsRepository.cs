using EcomBackend.Domain.Entities.Pricing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Pricing
{
    public interface ITaxCategoryProductsRepository
    {
        Task<IEnumerable<TaxCategoryProduct>> GetAsync();
        Task<TaxCategoryProduct?> GetByIdAsync(Guid id);
        Task<TaxCategoryProduct> CreateAsync(TaxCategoryProduct taxCategoryProduct);
        Task<TaxCategoryProduct?> UpdateAsync(TaxCategoryProduct taxCategoryProduct);
    }
}
