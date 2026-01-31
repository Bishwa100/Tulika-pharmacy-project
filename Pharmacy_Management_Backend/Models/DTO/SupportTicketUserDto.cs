namespace Pharmacy_Management_Backend.Models.DTO
{
    public class SupportTicketUserDto
    {
        public Guid TicketId { get; set; }
        public Guid UserId { get; set; }
        public string IssueDescription { get; set; } = string.Empty;
        public string Status { get; set; } = "Open"; // Open / Resolved
    }
}
