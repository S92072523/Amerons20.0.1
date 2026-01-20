using EcomBackend.Domain.Entities.Marketing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Marketing
{
    public interface ICustomerSegmentsRepository
    {
        Task<IEnumerable<CustomerSegment>> GetAsync();
        Task<CustomerSegment?> GetByIdAsync(Guid id);
        Task<CustomerSegment> CreateAsync(CustomerSegment segment);
        Task<CustomerSegment?> UpdateAsync(CustomerSegment segment);
    }
}
