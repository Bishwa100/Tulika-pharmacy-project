using System.ComponentModel.DataAnnotations;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class UpdateUserProfileDto
    {
        [Required]
        [Phone]
        public string? PhoneNumber { get; set; }

        [Required]
        public string? Address { get; set; }
        
        [DataType(DataType.Password)]

        public string? Password { get; set; }
    }
}
