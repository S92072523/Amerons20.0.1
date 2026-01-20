using EcomBackend.Domain.Entities.Shipping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Shipping
{
    public interface IDeliveryWindowsRepository
    {
        Task<IEnumerable<DeliveryWindow>> GetAsync();
        Task<DeliveryWindow?> GetByIdAsync(Guid id);
        Task<DeliveryWindow> CreateAsync(DeliveryWindow window);
        Task<DeliveryWindow?> UpdateAsync(DeliveryWindow window);
    }
}
