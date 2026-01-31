using System.ComponentModel.DataAnnotations;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class SupportTicketCreateDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public string IssueDescription { get; set; }
    }
}
