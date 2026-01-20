using AutoMapper;
using EcomBackend.Application.DTOs.Sales;
using EcomBackend.Application.Interfaces.Catalog;
using EcomBackend.Application.Interfaces.Sales;
using EcomBackend.Domain.Entities.Catalog;
using EcomBackend.Domain.Entities.Sales;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/cart-items")]
    public class CartItemsController : ControllerBase
    {
        private readonly ICartItemsRepository _repo;
        private readonly IProductVariantsRepository _variantsRepo;
        private readonly IProductsRepository _productsRepo;
        private readonly IMapper _mapper;
        private readonly ILogger<CartItemsController> _logger;

        public CartItemsController(
            ICartItemsRepository repo, 
            IProductVariantsRepository variantsRepo, 
            IProductsRepository productsRepo,
            IMapper mapper, 
            ILogger<CartItemsController> logger)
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
            var rows = _mapper.Map<IEnumerable<CartItemDto>>(items);

            var columns = new[]
            {
                new { key = "cartId", label = "CartId" },
                new { key = "lineNumber", label = "LineNumber" },
                new { key = "productVariantId", label = "ProductVariantId" },
                new { key = "quantity", label = "Quantity" },
                new { key = "unitPrice", label = "UnitPrice" },
                new { key = "configurationJson", label = "ConfigurationJson" },
                new { key = "isActive", label = "IsActive" }
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{cartId:guid}/{lineNumber:int}")]
        public async Task<ActionResult> GetById(Guid cartId, int lineNumber)
        {
            var item = await _repo.GetByIdAsync(cartId, lineNumber);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<CartItemDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CartItemDto dto)
        {
            _logger.LogInformation("CartItems.Create called with ProductVariantId={ProductVariantId}, CartId={CartId}", 
                dto.ProductVariantId, dto.CartId);
            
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
            
            var entity = _mapper.Map<CartItem>(dto);
            var created = await _repo.CreateAsync(entity);
            _logger.LogInformation("CartItem created successfully with CartId={CartId}, LineNumber={LineNumber}", 
                created.CartId, created.LineNumber);
            return CreatedAtAction(nameof(Get), new { id = created.CartId }, _mapper.Map<CartItemDto>(created));
        }

        [HttpPut("{cartId:guid}/{lineNumber:int}")]
        public async Task<ActionResult> Update(Guid cartId, int lineNumber, [FromBody] CartItemDto dto)
        {
            var existing = await _repo.GetByIdAsync(cartId, lineNumber);
            if (existing == null) return NotFound();
            var entity = _mapper.Map<CartItem>(dto);
            entity.CartId = cartId;
            entity.LineNumber = lineNumber;
            var updated = await _repo.UpdateAsync(entity);
            return Ok(_mapper.Map<CartItemDto>(updated));
        }
    }
}