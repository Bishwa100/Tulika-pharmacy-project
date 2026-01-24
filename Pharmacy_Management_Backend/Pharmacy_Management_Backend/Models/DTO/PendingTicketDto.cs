namespace Pharmacy_Management_Backend.Models.DTO
{
    public class PendingTicketDto
    {
        public Guid TicketId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string IssueDescription { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
}
