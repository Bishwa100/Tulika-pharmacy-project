using System.ComponentModel.DataAnnotations;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models
{
    public class Pharmacist
    {
        [Key]
        public Guid PhId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string Specialization { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [Required, StringLength(100)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [StringLength(15)]
        public string Phone { get; set; }

        [Required]
        public PharmacistStatus Status { get; set; } // Active / Inactive
        public string Role { get; set; }
    }
}
