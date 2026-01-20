using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IProductMediaRepository
    {
        Task<IEnumerable<ProductMedia>> GetAsync();
        Task<ProductMedia?> GetByIdAsync(Guid id);
        Task<ProductMedia> CreateAsync(ProductMedia media);
        Task<ProductMedia?> UpdateAsync(ProductMedia media);
    }
}
