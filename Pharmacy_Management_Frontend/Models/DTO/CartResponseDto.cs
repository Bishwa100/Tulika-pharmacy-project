using System.Text.Json.Serialization;

namespace Pharmacy_Management_Frontend.Models.DTO
{
    public class CartResponseDto
    {
       
        [JsonPropertyName("totalPrice")] // Match backend JSON
        public decimal TotalPrice { get; set; }

        [JsonPropertyName("items")] // Match backend JSON
        public List<CartDto> Items { get; set; } = new List<CartDto>();
    }
}

