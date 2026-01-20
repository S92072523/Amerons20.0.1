using EcomBackend.Application.DTOs.Sales;
using EcomBackend.Application.Interfaces.Sales;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace EcomBackend.Api.Controllers
{
    [ApiController]
    [Route("api/cart-view")]
    public class CartViewController : ControllerBase
    {
        private readonly ICartViewService _service;

        public CartViewController(ICartViewService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<CartViewDto>> Get([FromQuery] Guid? cartId, [FromQuery] string? sessionId)
        {
            var cart = await _service.GetCartAsync(cartId, sessionId);
            if (cart == null)
            {
                return NotFound(new { message = "Cart not found." });
            }

            return Ok(cart);
        }
    }
}
