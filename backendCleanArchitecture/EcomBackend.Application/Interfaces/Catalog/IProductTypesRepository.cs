using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IProductTypesRepository
    {
        Task<IEnumerable<ProductType>> GetAsync();
        Task<ProductType?> GetByIdAsync(Guid id);
        Task<ProductType> CreateAsync(ProductType productType);
        Task<ProductType?> UpdateAsync(ProductType productType);
    }
}
