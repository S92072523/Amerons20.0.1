using AutoMapper;
using EcomBackend.Application.DTOs.Sales;
using EcomBackend.Application.Interfaces.Sales;
using EcomBackend.Domain.Entities.Sales;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/carts")]
    public class CartsController : ControllerBase
    {
        private readonly ICartsRepository _repo;
        private readonly ICartItemsRepository _cartItemsRepo;
        private readonly IMapper _mapper;

        public CartsController(ICartsRepository repo, ICartItemsRepository cartItemsRepo, IMapper mapper)
        {
            _repo = repo;
            _cartItemsRepo = cartItemsRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            var items = await _repo.GetAsync();
            var rows = _mapper.Map<IEnumerable<CartDto>>(items);

            var columns = new[]
            {
                new { key = "cartId", label = "CartId" },
                new { key = "customerId", label = "CustomerId" },
                new { key = "customerEmail", label = "CustomerEmail" },
                new { key = "customerName", label = "CustomerName" },
                new { key = "sessionId", label = "SessionId" },
                new { key = "currencyCode", label = "CurrencyCode" },
                new { key = "isActive", label = "IsActive" },
                new { key = "createdAt", label = "CreatedAt" },
                new { key = "updatedAt", label = "UpdatedAt" },
            };

            return Ok(new { columns, rows });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult> GetById(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(_mapper.Map<CartDto>(entity));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CartDto dto)
        {
            var entity = _mapper.Map<Cart>(dto);
            entity.CartId = Guid.NewGuid();
            var created = await _repo.CreateAsync(entity);
            return CreatedAtAction(nameof(Get), new { id = created.CartId }, _mapper.Map<CartDto>(created));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] CartDto dto)
        {
            var entity = _mapper.Map<Cart>(dto);
            entity.CartId = id;
            var updated = await _repo.UpdateAsync(entity);
            if (updated == null) return NotFound();
            return Ok(_mapper.Map<CartDto>(updated));
        }

        /// <summary>
        /// Get active cart for a specific customer
        /// </summary>
        [HttpGet("customer/{customerId:guid}")]
        public async Task<ActionResult> GetByCustomerId(Guid customerId)
        {
            var cart = await _repo.GetByCustomerIdAsync(customerId);
            if (cart == null) return NotFound();
            return Ok(_mapper.Map<CartDto>(cart));
        }

        /// <summary>
        /// Get cart by session ID (for guest users)
        /// </summary>
        [HttpGet("session/{sessionId}")]
        public async Task<ActionResult> GetBySessionId(string sessionId)
        {
            var cart = await _repo.GetBySessionIdAsync(sessionId);
            if (cart == null) return NotFound();
            return Ok(_mapper.Map<CartDto>(cart));
        }

        /// <summary>
        /// Merge guest cart items into authenticated user's cart
        /// </summary>
        [HttpPost("merge-guest-cart")]
        public async Task<ActionResult> MergeGuestCart([FromBody] MergeGuestCartRequest request)
        {
            if (request.CustomerId == Guid.Empty)
                return BadRequest("CustomerId is required");

            // Get or create cart for customer
            var cart = await _repo.GetByCustomerIdAsync(request.CustomerId);
            if (cart == null)
            {
                cart = await _repo.CreateAsync(new Cart
                {
                    CartId = Guid.NewGuid(),
                    CustomerId = request.CustomerId,
                    CurrencyCode = "USD",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }

            // Get existing cart items to determine next line number and check for duplicates
            var existingItems = (await _cartItemsRepo.GetByCartIdAsync(cart.CartId)).ToList();
            var maxLineNumber = existingItems.Any() ? existingItems.Max(i => i.LineNumber) : 0;

            // Add guest cart items, merging quantities for duplicates
            foreach (var guestItem in request.GuestCartItems ?? Enumerable.Empty<GuestCartItemDto>())
            {
                // Check if the same product with same configuration already exists
                var existingItem = existingItems.FirstOrDefault(e =>
                {
                    if (e.ProductVariantId != guestItem.ProductVariantId)
                        return false;

                    // Parse configuration JSON to compare size and finish
                    if (string.IsNullOrEmpty(e.ConfigurationJson) && string.IsNullOrEmpty(guestItem.ConfigurationJson))
                        return true;

                    try
                    {
                        var existingConfig = string.IsNullOrEmpty(e.ConfigurationJson) 
                            ? new { size = (string?)null, finish = (string?)null }
                            : System.Text.Json.JsonSerializer.Deserialize<dynamic>(e.ConfigurationJson);
                        var guestConfig = string.IsNullOrEmpty(guestItem.ConfigurationJson)
                            ? new { size = (string?)null, finish = (string?)null }
                            : System.Text.Json.JsonSerializer.Deserialize<dynamic>(guestItem.ConfigurationJson);

                        using var existingDoc = System.Text.Json.JsonDocument.Parse(e.ConfigurationJson ?? "{}");
                        using var guestDoc = System.Text.Json.JsonDocument.Parse(guestItem.ConfigurationJson ?? "{}");

                        var existingSize = existingDoc.RootElement.TryGetProperty("size", out var es) ? es.GetString() : null;
                        var existingFinish = existingDoc.RootElement.TryGetProperty("finish", out var ef) ? ef.GetString() : null;
                        var guestSize = guestDoc.RootElement.TryGetProperty("size", out var gs) ? gs.GetString() : null;
                        var guestFinish = guestDoc.RootElement.TryGetProperty("finish", out var gf) ? gf.GetString() : null;

                        return existingSize == guestSize && existingFinish == guestFinish;
                    }
                    catch
                    {
                        return false;
                    }
                });

                if (existingItem != null)
                {
                    // Update quantity of existing item
                    existingItem.Quantity += guestItem.Quantity;
                    existingItem.IsActive = true; // Ensure it's active
                    await _cartItemsRepo.UpdateAsync(existingItem);
                }
                else
                {
                    // Add as new item
                    maxLineNumber++;
                    var cartItem = new CartItem
                    {
                        CartId = cart.CartId,
                        LineNumber = maxLineNumber,
                        ProductVariantId = guestItem.ProductVariantId,
                        Quantity = guestItem.Quantity,
                        UnitPrice = guestItem.UnitPrice,
                        ConfigurationJson = guestItem.ConfigurationJson,
                        IsActive = true
                    };
                    await _cartItemsRepo.CreateAsync(cartItem);
                }
            }

            // Update cart timestamp
            cart.UpdatedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(cart);

            return Ok(new { message = "Guest cart merged successfully", cartId = cart.CartId });
        }
    }

    /// <summary>
    /// Request model for merging guest cart
    /// </summary>
    public class MergeGuestCartRequest
    {
        public Guid CustomerId { get; set; }
        public List<GuestCartItemDto>? GuestCartItems { get; set; }
    }

    /// <summary>
    /// DTO for guest cart items being merged
    /// </summary>
    public class GuestCartItemDto
    {
        public Guid ProductVariantId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? ConfigurationJson { get; set; }
    }
}
