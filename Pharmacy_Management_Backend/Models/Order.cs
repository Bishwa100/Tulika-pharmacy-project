using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models
{
    public class Order
    {
        [Key]
        public Guid OrderId { get; set; }

        [ForeignKey("User")]
        public Guid CustomerId { get; set; }
        public User User { get; set; }

        public Guid? PrescriptionId { get; set; }
        public DateTime IssuedDate { get; set; }

        public DateTime ExpectedDate { get; set; }


        public OrderStatus Status { get; set; } // Pending / Approved / Delivered

        public decimal TotalPrice { get; set; }


        public List<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();
    }
}
