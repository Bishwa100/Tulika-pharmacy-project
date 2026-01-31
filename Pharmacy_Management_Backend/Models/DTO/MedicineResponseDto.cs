using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class MedicineResponseDto
    {
        public Guid MedicineId { get; set; }
        public string MedicineName { get; set; }
        public Category Category { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string ImagePath { get; set; }
    }
}
