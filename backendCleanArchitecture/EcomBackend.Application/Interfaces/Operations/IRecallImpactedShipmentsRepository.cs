using EcomBackend.Domain.Entities.Operations;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Operations
{
    public interface IRecallImpactedShipmentsRepository
    {
        Task<IEnumerable<RecallImpactedShipment>> GetAsync();
    }
}
