using EcomBackend.Domain.Entities.Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.System
{
    public interface IUsersRepository
    {
        Task<IEnumerable<User>> GetAsync();
        Task<User?> GetByIdAsync(Guid id);
        Task<User> CreateAsync(User user);
        Task<User?> UpdateAsync(User user);
    }
}
