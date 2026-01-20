using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IProductAttributeValuesRepository
    {
        Task<IEnumerable<ProductAttributeValue>> GetAsync();
        Task<ProductAttributeValue?> GetByIdAsync(Guid id);
        Task<ProductAttributeValue> CreateAsync(ProductAttributeValue value);
        Task<ProductAttributeValue?> UpdateAsync(ProductAttributeValue value);
    }
}
