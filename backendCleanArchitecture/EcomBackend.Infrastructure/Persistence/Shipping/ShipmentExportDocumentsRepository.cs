using Dapper;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Infrastructure.Persistence.Shipping
{
    public class ShipmentExportDocumentsRepository : IShipmentExportDocumentsRepository
    {
        private readonly string _cs;
        public ShipmentExportDocumentsRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("DefaultConnection")!;

        public async Task<IEnumerable<ShipmentExportDocument>> GetAsync()
        {
            const string sql = @"
                SELECT sed.ShipmentExportDocumentId,
                       sed.ShipmentId,
                       s.TrackingNumber AS ShipmentNumber,
                       sed.DocumentType,
                       sed.DocumentUrl,
                       sed.CreatedAt,
                       sed.IsActive
                FROM Shipping.ShipmentExportDocuments sed
                INNER JOIN Shipping.Shipments s ON s.ShipmentId = sed.ShipmentId
                ORDER BY sed.CreatedAt DESC";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryAsync<ShipmentExportDocument>(sql);
        }

        public async Task<ShipmentExportDocument> CreateAsync(ShipmentExportDocument entity)
        {
            const string sql = @"
                INSERT INTO Shipping.ShipmentExportDocuments (ShipmentExportDocumentId, ShipmentId, DocumentType, DocumentUrl, CreatedAt, IsActive)
                VALUES (@ShipmentExportDocumentId, @ShipmentId, @DocumentType, @DocumentUrl, @CreatedAt, @IsActive)";

            using var conn = new SqlConnection(_cs);
            await conn.ExecuteAsync(sql, entity);
            return entity;
        }

        public async Task<ShipmentExportDocument?> GetByIdAsync(Guid id)
        {
            const string sql = @"
                SELECT ShipmentExportDocumentId, ShipmentId, DocumentType, DocumentUrl, CreatedAt, IsActive
                FROM Shipping.ShipmentExportDocuments
                WHERE ShipmentExportDocumentId = @id";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShipmentExportDocument>(sql, new { id });
        }

        public async Task<ShipmentExportDocument?> UpdateAsync(ShipmentExportDocument entity)
        {
            const string sql = @"
                UPDATE Shipping.ShipmentExportDocuments
                SET ShipmentId = @ShipmentId,
                    DocumentType = @DocumentType,
                    DocumentUrl = @DocumentUrl,
                    IsActive = @IsActive
                OUTPUT INSERTED.*
                WHERE ShipmentExportDocumentId = @ShipmentExportDocumentId";

            using var conn = new SqlConnection(_cs);
            return await conn.QueryFirstOrDefaultAsync<ShipmentExportDocument>(sql, entity);
        }
    }
}
