using System;

namespace EcomBackend.Domain.Entities.Operations
{
    public class AuditLog
    {
        public long AuditLogId { get; set; }
        public Guid? UserId { get; set; }
        public string? UserEmail { get; set; }
        public string? UserGivenName { get; set; }
        public string? UserFamilyName { get; set; }
        public string EntityType { get; set; } = null!;
        public Guid EntityId { get; set; }
        public string Action { get; set; } = null!;
        public string? ChangesJson { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
