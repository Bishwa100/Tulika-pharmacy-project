using System.ComponentModel.DataAnnotations;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class CreateUserProfileDto
    {
      
            [Required]
            public string Name { get; set; }

            [Required, EmailAddress]
            public string Email { get; set; }

            [Required, MinLength(6)]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            public string Phone { get; set; }
            public string Address { get; set; }
        }
    }

