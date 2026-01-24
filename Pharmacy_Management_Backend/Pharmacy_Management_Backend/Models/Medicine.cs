using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models
{
    public class Medicine
    {
     
            [Key]
            public Guid MedicineId { get; set; }

            [Required]
            public string medicineName { get; set; } = string.Empty;

        [Required]
        public Category Category { get; set; } // Tablet, Syrup, Injection

            [Required]
            public decimal Price { get; set; }

            public int StockQuantity { get; set; }

            public DateTime? ExpiryDate { get; set; }
            public string? ImagePath { get; set; }
            [NotMapped]
            public  IFormFile ImageFile { get; set; }
       
    }
}
