using System.ComponentModel.DataAnnotations;

namespace Pharmacy_Management_Backend.Models
{
    public class User
    {
        [Key]
        public Guid CustomerId { get; set; }
                                    
        [Required, StringLength(100)]
        public string Name { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [Required, StringLength(100)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [StringLength(15)]
        public string Phone { get; set; }

        public string Address { get; set; }
        [Required]
        public string Role { get; set; } // Customer / Admin


    }
}
