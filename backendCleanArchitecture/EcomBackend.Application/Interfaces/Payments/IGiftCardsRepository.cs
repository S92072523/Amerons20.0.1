using EcomBackend.Domain.Entities.Payments;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Payments
{
    public interface IGiftCardsRepository
    {
        Task<IEnumerable<GiftCard>> GetAsync();
        Task<GiftCard?> GetByIdAsync(Guid id);
        Task<GiftCard> CreateAsync(GiftCard giftCard);
        Task<GiftCard?> UpdateAsync(GiftCard giftCard);
    }
}
