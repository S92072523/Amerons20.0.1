using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IProductTagsRepository
    {
        Task<IEnumerable<ProductTag>> GetAsync();
        Task<ProductTag?> GetByIdAsync(Guid id);
        Task<ProductTag> CreateAsync(ProductTag tag);
        Task<ProductTag?> UpdateAsync(ProductTag tag);
    }
}
