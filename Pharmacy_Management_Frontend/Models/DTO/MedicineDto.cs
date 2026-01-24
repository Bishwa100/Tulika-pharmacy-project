using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy_Management_Frontend.Models.DTO
{
    public class MedicineDto
    {
        public string medicineName { get; set; } = string.Empty;
        
        public decimal Price { get; set; }

        public int StockQuantity { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
