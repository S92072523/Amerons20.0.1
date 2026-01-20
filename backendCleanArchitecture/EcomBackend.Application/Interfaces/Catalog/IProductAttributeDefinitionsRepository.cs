using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IProductAttributeDefinitionsRepository
    {
        Task<IEnumerable<ProductAttributeDefinition>> GetAsync();
        Task<ProductAttributeDefinition?> GetByIdAsync(Guid id);
        Task<ProductAttributeDefinition> CreateAsync(ProductAttributeDefinition definition);
        Task<ProductAttributeDefinition?> UpdateAsync(ProductAttributeDefinition definition);
    }
}
