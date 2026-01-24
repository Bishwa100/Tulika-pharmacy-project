using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models
{
    public class SupportTicket
    {
        [Key]
        public Guid TicketId { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }
        public User User { get; set; }

        public string IssueDescription { get; set; }

        public TicketStatus TicketStatus { get; set; } // Open / Resolved

        public DateTime CreatedDate { get; set; }

        public DateTime? ResolvedDate { get; set; }

        [ForeignKey("Pharmacist")]
        public Guid? PhId { get; set; }
        public Pharmacist Pharmacist { get; set; }
    }
}
