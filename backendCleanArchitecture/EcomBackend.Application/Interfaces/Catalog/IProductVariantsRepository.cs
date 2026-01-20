using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IProductVariantsRepository
    {
        Task<IEnumerable<ProductVariant>> GetAsync();
        Task<ProductVariant?> GetByIdAsync(Guid id);
        Task<ProductVariant?> GetFirstByProductIdAsync(Guid productId);
        Task<ProductVariant> CreateAsync(ProductVariant productVariant);
        Task<ProductVariant?> UpdateAsync(ProductVariant productVariant);
    }
}
