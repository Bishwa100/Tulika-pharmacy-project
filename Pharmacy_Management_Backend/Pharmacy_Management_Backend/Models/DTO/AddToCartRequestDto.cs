using System.ComponentModel.DataAnnotations;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class AddToCartRequestDto
    {
        [Required]
        public Guid CustomerId { get; set; }

        [Required]
        public Guid MedicineId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }

}
