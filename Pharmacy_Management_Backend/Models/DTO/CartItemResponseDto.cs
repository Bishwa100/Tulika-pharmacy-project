namespace Pharmacy_Management_Backend.Models.DTO
{
    public class CartItemResponseDto
    {
        public string MedicineName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
