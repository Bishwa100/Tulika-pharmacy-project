using System.ComponentModel.DataAnnotations;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class CreateOrderDto
    {
        [Required]
        public Guid CustomerId { get; set; }

        [Required]
        public Guid PharmacistId { get; set; }

        public string DoctorName { get; set; }

        [Required]
        public IFormFile PrescriptionFile { get; set; }

        [Required]
        public List<CreateOrderItemDto> Items { get; set; }
    }
}
