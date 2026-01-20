using EcomBackend.Application.DTOs.Sales;
using System;
using System.Threading.Tasks;

namespace EcomBackend.Application.Interfaces.Sales
{
    public interface ICartViewService
    {
        Task<CartViewDto?> GetCartAsync(Guid? cartId = null, string? sessionId = null);
    }
}
