using EcomBackend.Domain.Entities.Pricing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Pricing
{
    public interface IPriceListsRepository
    {
        Task<IEnumerable<PriceList>> GetAsync();
        Task<PriceList?> GetByIdAsync(Guid id);
        Task<PriceList> CreateAsync(PriceList priceList);
        Task<PriceList?> UpdateAsync(PriceList priceList);
    }
}
