using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IDepartmentProductsRepository
    {
        Task<IEnumerable<DepartmentProduct>> GetAsync(string? departmentKey = null);
        Task<DepartmentProduct?> GetByIdAsync(Guid productId);
        Task<DepartmentProduct> CreateAsync(DepartmentProduct departmentProduct);
        Task<DepartmentProduct?> UpdateAsync(DepartmentProduct departmentProduct);
    }
}
