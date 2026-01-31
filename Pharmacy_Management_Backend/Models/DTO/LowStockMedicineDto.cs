namespace Pharmacy_Management_Backend.Models.DTO
{
    public class LowStockMedicineDto
    {
        public Guid MedicineId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
    }
}
