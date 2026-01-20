using EcomBackend.Domain.Entities.Inventory;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Inventory
{
    public interface IStockItemsRepository
    {
        Task<IEnumerable<StockItem>> GetAsync();
        Task<StockItem?> GetByIdAsync(Guid warehouseId, Guid productVariantId);
        Task<StockItem> CreateAsync(StockItem stockItem);
        Task<StockItem?> UpdateAsync(StockItem stockItem);
    }
}
