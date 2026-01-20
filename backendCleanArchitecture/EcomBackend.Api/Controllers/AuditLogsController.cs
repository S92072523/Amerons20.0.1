using AutoMapper;
using EcomBackend.Application.DTOs.Operations;
using EcomBackend.Application.Interfaces.Operations;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/audit-logs")]
    public class AuditLogsController : ControllerBase
    {
        private readonly IAuditLogsRepository _repo;
        private readonly IMapper _mapper;

        public AuditLogsController(IAuditLogsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<AuditLogDto>>(items);

            var columns = new[]
            {
                new { key = "auditLogId", label = "AuditLogId" },
                new { key = "userId", label = "UserId" },
                new { key = "userEmail", label = "UserEmail" },
                new { key = "userGivenName", label = "UserGivenName" },
                new { key = "userFamilyName", label = "UserFamilyName" },
                new { key = "entityType", label = "EntityType" },
                new { key = "entityId", label = "EntityId" },
                new { key = "action", label = "Action" },
                new { key = "changesJson", label = "ChangesJson" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
