using EcomBackend.Domain.Entities.Operations;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Operations
{
    public interface IProductRecallsRepository
    {
        Task<IEnumerable<ProductRecall>> GetAsync();
        Task<ProductRecall?> GetByIdAsync(Guid id);
        Task<ProductRecall> CreateAsync(ProductRecall productRecall);
        Task<ProductRecall?> UpdateAsync(ProductRecall productRecall);
    }
}
