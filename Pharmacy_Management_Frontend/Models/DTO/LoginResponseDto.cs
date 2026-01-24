namespace Pharmacy_Management_Frontend.Models.DTO
{
    public class LoginResponseDto
    {
        public string JwtToken { get; set; }
        public Guid UserId { get; set; }
        public string Role { get; set; }
    }
}
