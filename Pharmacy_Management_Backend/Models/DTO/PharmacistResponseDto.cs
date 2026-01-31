namespace Pharmacy_Management_Backend.Models.DTO
{
    public class PharmacistResponseDto
    {
        public Guid PhId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Specialization { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; }
    }
}
