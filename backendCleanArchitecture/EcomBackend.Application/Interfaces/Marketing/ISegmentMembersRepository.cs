using EcomBackend.Domain.Entities.Marketing;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Marketing
{
    public interface ISegmentMembersRepository
    {
        Task<IEnumerable<SegmentMember>> GetAsync();
        Task<SegmentMember?> GetByIdAsync(Guid customerSegmentId, Guid customerId);
        Task<SegmentMember> CreateAsync(SegmentMember member);
        Task<SegmentMember?> UpdateAsync(SegmentMember member);
    }
}
