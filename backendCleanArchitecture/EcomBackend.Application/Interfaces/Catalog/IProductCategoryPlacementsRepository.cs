using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IProductCategoryPlacementsRepository
    {
        Task<IEnumerable<ProductCategoryPlacement>> GetAsync();
        Task<ProductCategoryPlacement?> GetByIdAsync(Guid productId, Guid categoryId);
        Task<ProductCategoryPlacement> CreateAsync(ProductCategoryPlacement placement);
        Task<ProductCategoryPlacement?> UpdateAsync(ProductCategoryPlacement placement);
    }
}
