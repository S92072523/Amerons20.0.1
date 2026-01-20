using AutoMapper;
using EcomBackend.Application.DTOs.Shipping;
using EcomBackend.Application.Interfaces.Shipping;
using EcomBackend.Domain.Entities.Shipping;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/shipment-export-documents")]
    public class ShipmentExportDocumentsController : ControllerBase
    {
        private readonly IShipmentExportDocumentsRepository _repo;
        private readonly IMapper _mapper;

        public ShipmentExportDocumentsController(IShipmentExportDocumentsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<ShipmentExportDocumentDto>>(items);

            var columns = new[]
            {
                new { key = "shipmentExportDocumentId", label = "ShipmentExportDocumentId" },
                new { key = "shipmentId", label = "ShipmentId" },
                new { key = "shipmentNumber", label = "ShipmentNumber" },
                new { key = "documentType", label = "DocumentType" },
                new { key = "documentUrl", label = "DocumentUrl" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<ShipmentExportDocumentDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] ShipmentExportDocumentDto dto)
        {
            var entity = _mapper.Map<ShipmentExportDocument>(dto);
            entity.ShipmentExportDocumentId = Guid.NewGuid();
            if (dto == null) return BadRequest();
            entity.IsActive = dto.IsActive;
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.ShipmentExportDocumentId }, _mapper.Map<ShipmentExportDocumentDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] ShipmentExportDocumentDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<ShipmentExportDocument>(dto);
            entity.ShipmentExportDocumentId = id;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<ShipmentExportDocumentDto>(updated));
        }
    }
}
