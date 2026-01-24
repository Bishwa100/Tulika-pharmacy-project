using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models
{
    public class OrderDetails
    {
        [Key]
        public Guid OrderDetailsId { get; set; }

        public Guid OrderId { get; set; }   // FK property

        public Order Order { get; set; }    // Navigation
        public Guid MedicineId { get; set; }   // FK property

        public Medicine Medicine { get; set; }
        [Required]
        public string medicineName { get; set; } = string.Empty;

        [Required]
        public Category Category { get; set; }

        [Required]
        public decimal Price { get; set; }

        public int quantity { get; set; }
        public DateTime? DeliveredOn { get; set; }
    }

}
