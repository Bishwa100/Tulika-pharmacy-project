using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class PaymentRequestDto
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }
}