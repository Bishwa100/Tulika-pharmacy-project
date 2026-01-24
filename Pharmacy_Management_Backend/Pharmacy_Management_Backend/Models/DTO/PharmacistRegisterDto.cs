using Pharmacy_Management_Backend.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class PharmacistRegisterDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public string Specialization { get; set; }
        public string Phone { get; set; }
        public PharmacistStatus Status { get; internal set; }
       
    }
}