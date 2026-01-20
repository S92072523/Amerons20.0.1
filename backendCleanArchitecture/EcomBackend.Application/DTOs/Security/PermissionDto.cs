using System;

namespace EcomBackend.Application.DTOs.Security
{
    public class PermissionDto
    {
        public Guid PermissionId { get; set; }
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
