using System.ComponentModel.DataAnnotations;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class CartResponseDto
    {
        public Guid CartId { get; set; }
        public Guid CustomerId { get; set; }
        public decimal TotalPrice { get; set; }
        public List<CartItemResponseDto> Items { get; set; }
    }
}
