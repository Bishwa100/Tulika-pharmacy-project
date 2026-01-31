using System.Text.Json.Serialization;

namespace Pharmacy_Management_Frontend.Models.DTO
{
    public class CartDto
    {
        [JsonPropertyName("medicineId")]
        public Guid MedicineId { get; set; }

        [JsonPropertyName("medicineName")] // Match backend: cd.Medicine.medicineName
        public string medicineName { get; set; }

        [JsonPropertyName("imagePath")]
        public string? ImagePath { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }
        public int StockQuantity { get; set; }
    }
}
