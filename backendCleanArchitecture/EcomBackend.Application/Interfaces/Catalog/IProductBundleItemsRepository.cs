using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IProductBundleItemsRepository
    {
        Task<IEnumerable<ProductBundleItem>> GetAsync();
        Task<ProductBundleItem?> GetByIdAsync(Guid productBundleId, Guid productVariantId);
        Task<ProductBundleItem> CreateAsync(ProductBundleItem item);
        Task<ProductBundleItem?> UpdateAsync(ProductBundleItem item);
    }
}
