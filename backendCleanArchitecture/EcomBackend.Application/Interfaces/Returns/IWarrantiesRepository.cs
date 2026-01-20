using EcomBackend.Domain.Entities.Returns;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Returns
{
    public interface IWarrantiesRepository
    {
        Task<IEnumerable<Warranty>> GetAsync();
        Task<Warranty?> GetByIdAsync(Guid id);
        Task<Warranty> CreateAsync(Warranty warranty);
        Task<Warranty?> UpdateAsync(Warranty warranty);
    }
}
