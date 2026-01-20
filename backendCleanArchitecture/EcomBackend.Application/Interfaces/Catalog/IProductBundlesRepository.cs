using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IProductBundlesRepository
    {
        Task<IEnumerable<ProductBundle>> GetAsync();
        Task<ProductBundle?> GetByIdAsync(Guid id);
        Task<ProductBundle> CreateAsync(ProductBundle bundle);
        Task<ProductBundle?> UpdateAsync(ProductBundle bundle);
    }
}
