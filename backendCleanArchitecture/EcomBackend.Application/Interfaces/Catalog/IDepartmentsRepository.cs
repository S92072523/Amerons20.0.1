using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface IDepartmentsRepository
    {
        Task<IEnumerable<Department>> GetAsync();
        Task<Department> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(Department department);
        Task<bool> UpdateAsync(Department department);
        Task<bool> DeleteAsync(Guid id);
    }
}
