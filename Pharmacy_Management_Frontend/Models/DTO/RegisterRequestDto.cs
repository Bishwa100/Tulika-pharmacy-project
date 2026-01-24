using System.ComponentModel.DataAnnotations;

namespace Pharmacy_Management_Frontend.Models.DTO
{
    public class RegisterRequestDto
    {

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; }

        public string Phone { get; set; }
        public string Address { get; set; }

        [Required]
        public string Role { get; set; }
    }
}
