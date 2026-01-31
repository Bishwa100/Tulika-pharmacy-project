namespace Pharmacy_Management_Frontend.Models.DTO
{
    public class MedicineViewDto
    {
        public Guid MedicineId { get; set; }
        public string medicineName { get; set; } = string.Empty;
        public string Category { get; set; }
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string? ImagePath { get; set; }
    }
}
