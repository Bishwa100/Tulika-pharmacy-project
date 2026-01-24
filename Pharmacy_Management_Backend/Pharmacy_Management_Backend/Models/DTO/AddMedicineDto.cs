using System.ComponentModel.DataAnnotations;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class AddMedicineDto
    {
        [Required]
        public string MedicineName { get; set; }

        [Required]
        public Category Category { get; set; }

        [Required]
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public DateTime? ExpiryDate { get; set; }

        [Required]
        public IFormFile ImageFile { get; set; }
    }
}
