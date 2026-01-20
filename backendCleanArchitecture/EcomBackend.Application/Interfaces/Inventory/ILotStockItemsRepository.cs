using EcomBackend.Domain.Entities.Inventory;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Inventory
{
    public interface ILotStockItemsRepository
    {
        Task<IEnumerable<LotStockItem>> GetAsync();
        Task<LotStockItem?> GetByIdAsync(Guid warehouseId, Guid lotId);
        Task<LotStockItem> CreateAsync(LotStockItem lotStockItem);
        Task<LotStockItem?> UpdateAsync(LotStockItem lotStockItem);
    }
}
