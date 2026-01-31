using System.ComponentModel.DataAnnotations;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models.DTO
{

    public class CreateOrderItemDto
    {
        [Required]
        public Guid MedicineId { get; set; }
        [Required]
        public string MedicineName { get; set; } = string.Empty;

        [Required]
        public Category Category { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
