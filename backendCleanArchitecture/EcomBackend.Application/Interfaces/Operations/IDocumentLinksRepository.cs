using EcomBackend.Domain.Entities.Operations;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Operations
{
    public interface IDocumentLinksRepository
    {
        Task<IEnumerable<DocumentLink>> GetAsync();
        Task<DocumentLink?> GetByIdAsync(Guid id);
        Task<DocumentLink> CreateAsync(DocumentLink documentLink);
        Task<DocumentLink?> UpdateAsync(DocumentLink documentLink);
    }
}
