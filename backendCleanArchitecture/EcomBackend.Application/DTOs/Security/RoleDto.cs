using System;

namespace EcomBackend.Application.DTOs.Security
{
    public class RoleDto
    {
        public Guid RoleId { get; set; }
        public Guid? OrganizationScopeId { get; set; }
        public string Name { get; set; } = null!;
        public string? OrganizationName { get; set; }
        public bool IsActive { get; set; }
    }
}
