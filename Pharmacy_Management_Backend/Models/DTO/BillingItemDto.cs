namespace Pharmacy_Management_Backend.Models.DTO
{
    public class BillingItemDto
    {
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
    }
}
