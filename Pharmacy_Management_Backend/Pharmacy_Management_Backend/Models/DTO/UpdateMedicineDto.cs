using System.ComponentModel.DataAnnotations;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class UpdateMedicineDto
    {
        [Required]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        public DateTime? ExpiryDate { get; set; }
    }
}
