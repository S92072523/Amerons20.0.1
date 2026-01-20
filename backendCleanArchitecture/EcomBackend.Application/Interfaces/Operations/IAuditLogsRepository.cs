using EcomBackend.Domain.Entities.Operations;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Operations
{
    public interface IAuditLogsRepository
    {
        Task<IEnumerable<AuditLog>> GetAsync();
    }
}
