using EcomBackend.Domain.Entities.Content;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Content
{
    public interface ICollectionProductsRepository
    {
        Task<IEnumerable<CollectionProduct>> GetAsync();
        Task<CollectionProduct?> GetByIdAsync(Guid collectionId, Guid productId);
        Task<CollectionProduct> CreateAsync(CollectionProduct collectionProduct);
        Task<CollectionProduct?> UpdateAsync(CollectionProduct collectionProduct);
    }
}
