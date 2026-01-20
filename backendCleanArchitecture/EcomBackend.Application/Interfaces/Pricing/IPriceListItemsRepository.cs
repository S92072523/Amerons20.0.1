using EcomBackend.Domain.Entities.Pricing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Pricing
{
    public interface IPriceListItemsRepository
    {
        Task<IEnumerable<PriceListItem>> GetAsync();
        Task<PriceListItem?> GetByIdAsync(Guid priceListId, Guid productVariantId);
        Task<PriceListItem> CreateAsync(PriceListItem item);
        Task<PriceListItem?> UpdateAsync(PriceListItem item);
    }
}
