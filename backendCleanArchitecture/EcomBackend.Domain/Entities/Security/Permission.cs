using System;

namespace EcomBackend.Domain.Entities.Security
{
    public class Permission
    {
        public Guid PermissionId { get; set; }
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
