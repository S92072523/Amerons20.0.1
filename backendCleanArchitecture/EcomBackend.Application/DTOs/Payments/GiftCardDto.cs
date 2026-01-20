using System;

namespace EcomBackend.Application.DTOs.Payments
{
    public class GiftCardDto
    {
        public Guid GiftCardId { get; set; }
        public string Code { get; set; } = null!;
        public decimal Balance { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
