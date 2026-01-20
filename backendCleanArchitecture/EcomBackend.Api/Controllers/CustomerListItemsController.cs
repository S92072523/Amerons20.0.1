using AutoMapper;
using EcomBackend.Application.DTOs.Customers;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Application.Interfaces.Customers;
using EcomBackend.Domain.Entities.Catalog;
using EcomBackend.Domain.Entities.Customers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/customer-list-items")]
    public class CustomerListItemsController : ControllerBase
    {
        private readonly ICustomerListItemsRepository _repo;
        private readonly IProductVariantsRepository _variantsRepo;
        private readonly IProductsRepository _productsRepo;
        private readonly IMapper _mapper;
        private readonly ILogger<CustomerListItemsController> _logger;

        public CustomerListItemsController(
            ICustomerListItemsRepository repo, 
            IProductVariantsRepository variantsRepo,
            IProductsRepository productsRepo,
            IMapper mapper,
            ILogger<CustomerListItemsController> logger)
        {
            _repo = repo;
            _variantsRepo = variantsRepo;
            _productsRepo = productsRepo;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<CustomerListItemDto>>(items);

            var columns = new[]
            {
                new { key = "listId", label = "ListId" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "listName", label = "ListName" },
                new { key = "variantSku", label = "VariantSku" },
                new { key = "productName", label = "ProductName" },
                new { key = "quantity", label = "Quantity" },
                new { key = "note", label = "Note" },
                new { key = "isActive", label = "IsActive" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("list/{listId:guid}")]
        public async Task<ActionResult> GetByListId(Guid listId)
        {
            var items = await _repo.GetByListIdAsync(listId);
            return Ok(_mapper.Map<IEnumerable<CustomerListItemDto>>(items));
        }

        [HttpGet("{listId:guid}/{productVariantId:guid}")]
        public async Task<ActionResult> GetById(Guid listId, Guid productVariantId)
        {
            var item = await _repo.GetByIdAsync(listId, productVariantId);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<CustomerListItemDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CustomerListItemDto dto)
        {
            _logger.LogInformation("CustomerListItems.Create called with ProductVariantId={ProductVariantId}, ListId={ListId}", 
                dto.ProductVariantId, dto.ListId);

            // Validate and resolve ProductVariantId
            var variant = await _variantsRepo.GetByIdAsync(dto.ProductVariantId);
            _logger.LogInformation("Lookup by VariantId result: {Found}", variant != null);

            if (variant == null)
            {
                // If not found as a VariantId, try to find a variant by ProductId
                variant = await _variantsRepo.GetFirstByProductIdAsync(dto.ProductVariantId);
                _logger.LogInformation("Lookup by ProductId result: {Found}", variant != null);

                if (variant == null)
                {
                    // Check if the ID is a valid ProductId and auto-create a default variant
                    var product = await _productsRepo.GetByIdAsync(dto.ProductVariantId);
                    _logger.LogInformation("Lookup Product result: {Found}", product != null);

                    if (product != null)
                    {
                        // Create a default variant for this product
                        var newVariant = new ProductVariant
                        {
                            ProductVariantId = Guid.NewGuid(),
                            ProductId = product.ProductId,
                            Sku = $"{product.SkuRoot ?? product.ProductId.ToString().Substring(0, 8)}-DEFAULT",
                            Status = "Active",
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow,
                        };

                        try
                        {
                            variant = await _variantsRepo.CreateAsync(newVariant);
                            _logger.LogInformation("Auto-created ProductVariant {VariantId} for Product {ProductId}",
                                variant.ProductVariantId, product.ProductId);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to auto-create ProductVariant for Product {ProductId}", product.ProductId);
                            return BadRequest(new { error = $"Failed to create product variant: {ex.Message}" });
                        }
                    }
                    else
                    {
                        _logger.LogWarning("ProductVariant and Product not found for ID: {Id}", dto.ProductVariantId);
                        return BadRequest(new { error = $"ProductVariant not found for ID: {dto.ProductVariantId}. Please ensure a product variant exists." });
                    }
                }

                // Use the actual variant ID
                dto.ProductVariantId = variant.ProductVariantId;
                _logger.LogInformation("Resolved to ProductVariantId={ProductVariantId}", dto.ProductVariantId);
            }

            // Check if item already exists in the list
            var existing = await _repo.GetByIdAsync(dto.ListId, dto.ProductVariantId);
            if (existing != null)
            {
                // Update quantity instead of creating duplicate
                existing.Quantity += dto.Quantity > 0 ? dto.Quantity : 1;
                existing.IsActive = true;
                var updated = await _repo.UpdateAsync(existing);
                _logger.LogInformation("Updated existing wishlist item quantity");
                return Ok(_mapper.Map<CustomerListItemDto>(updated));
            }

            var entity = _mapper.Map<CustomerListItem>(dto);
            var created = await _repo.CreateAsync(entity);
            _logger.LogInformation("CustomerListItem created successfully with ListId={ListId}, ProductVariantId={ProductVariantId}",
                created.ListId, created.ProductVariantId);
            return CreatedAtAction(nameof(Get), new { listId = created.ListId, productVariantId = created.ProductVariantId },
                _mapper.Map<CustomerListItemDto>(created));
        }

        [HttpPut("{listId:guid}/{productVariantId:guid}")]
        public async Task<ActionResult> Update(Guid listId, Guid productVariantId, [FromBody] CustomerListItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(listId, productVariantId);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<CustomerListItem>(dto);
            entity.ListId = listId;
            entity.ProductVariantId = productVariantId;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<CustomerListItemDto>(updated));
        }
    }
}
