using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models
{
    public class Payment
    {
        [Key]
        public Guid PaymentId { get; set; }

        [ForeignKey("User")]
        public Guid CustomerId { get; set; }
        public User User { get; set; }

        [ForeignKey("Order")]
        public Guid OrderId { get; set; } // Added Order Link
        public Order Order { get; set; }

        public decimal Amount { get; set; }
        public string Status { get; set; } = "Completed"; // To filter only completed ones

        public PaymentMethod PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}