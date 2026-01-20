using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IProductSuppliersRepository
    {
        Task<IEnumerable<ProductSupplier>> GetAsync();
        Task<ProductSupplier?> GetByIdAsync(Guid id);
        Task<ProductSupplier> CreateAsync(ProductSupplier supplier);
        Task<ProductSupplier?> UpdateAsync(ProductSupplier supplier);
    }
}
