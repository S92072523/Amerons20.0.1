using EcomBackend.Domain.Entities.Shipping;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Shipping
{
    public interface IShipmentExportDocumentsRepository
    {
        Task<IEnumerable<ShipmentExportDocument>> GetAsync();
        Task<ShipmentExportDocument?> GetByIdAsync(Guid id);
        Task<ShipmentExportDocument> CreateAsync(ShipmentExportDocument entity);
        Task<ShipmentExportDocument?> UpdateAsync(ShipmentExportDocument entity);
    }
}
