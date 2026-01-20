using EcomBackend.Domain.Entities.Analytics;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Analytics
{
    public interface ISessionEventsRepository
    {
        Task<IEnumerable<SessionEvent>> GetAsync();
    }
}
