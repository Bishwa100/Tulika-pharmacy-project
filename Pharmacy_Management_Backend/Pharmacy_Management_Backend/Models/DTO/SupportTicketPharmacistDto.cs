namespace Pharmacy_Management_Backend.Models.DTO
{
    public class SupportTicketPharmacistDto
    {
        public Guid TicketId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string Action { get; set; } = "Open"; // Open / Resolved
    }
}
