using AutoMapper;
using EcomBackend.Application.DTOs.Operations;
using EcomBackend.Application.Interfaces.Operations;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/recall-impacted-shipments")]
    public class RecallImpactedShipmentsController : ControllerBase
    {
        private readonly IRecallImpactedShipmentsRepository _repo;
        private readonly IMapper _mapper;

        public RecallImpactedShipmentsController(IRecallImpactedShipmentsRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<RecallImpactedShipmentDto>>(items);

            var columns = new[]
            {
                new { key = "productRecallId", label = "ProductRecallId" },
                new { key = "recallCode", label = "RecallCode" },
                new { key = "shipmentId", label = "ShipmentId" },
                new { key = "shipmentNumber", label = "ShipmentNumber" },
                new { key = "orderId", label = "OrderId" },
                new { key = "orderLineNumber", label = "OrderLineNumber" },
                new { key = "lotId", label = "LotId" },
                new { key = "lotNumber", label = "LotNumber" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "productName", label = "ProductName" },
                new { key = "quantity", label = "Quantity" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }
    }
}
