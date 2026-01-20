using System;

namespace EcomBackend.Application.DTOs.Security
{
    public class RolePermissionDto
    {
        public string? RolePermissionId { get; set; }
        public Guid RoleId { get; set; }
        public Guid? OrganizationScopeId { get; set; }
        public string? OrganizationName { get; set; }
        public string RoleName { get; set; } = null!;
        public Guid PermissionId { get; set; }
        public string PermissionCode { get; set; } = null!;
        public string? PermissionDescription { get; set; }
    }
}
