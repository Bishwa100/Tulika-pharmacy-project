using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pharmacy_Management_Backend.Models
{
    public class CartDetails
    {
        [Key]
        public Guid CartDetailsId { get; set; }

        [ForeignKey("Cart")]
        public Guid CartId { get; set; }
        public Cart Cart { get; set; }

        [ForeignKey("Medicine")]
        public Guid MedicineId { get; set; }
        public Medicine Medicine { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }
}
