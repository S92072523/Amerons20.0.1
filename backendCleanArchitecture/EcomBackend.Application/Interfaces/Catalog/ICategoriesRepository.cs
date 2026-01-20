using EcomBackend.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Catalog
{
    public interface ICategoriesRepository
    {
        Task<IEnumerable<Category>> GetAsync();
        Task<Category?> GetByIdAsync(Guid id);
        Task<Category> CreateAsync(Category category);
        Task<Category?> UpdateAsync(Category category);
        Task SetCategoryActiveCascadeAsync(Guid categoryId, bool isActive);
    }
}
