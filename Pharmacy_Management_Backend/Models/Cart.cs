using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models
{
    public class Cart
    {
        [Key]
        public Guid CartId { get; set; }

        [ForeignKey("User")]
        public Guid CustomerId { get; set; }
        public User User { get; set; }

        public decimal OverallPrice { get; set; }

        public CartStatus Status { get; set; } // Open / Ordered
        public ICollection<CartDetails> CartDetails { get; set; } = new List<CartDetails>();
    }
}
