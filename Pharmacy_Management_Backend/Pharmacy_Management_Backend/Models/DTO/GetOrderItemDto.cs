using System.ComponentModel.DataAnnotations;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class GetOrderItemDto
    {
        public string MedicineName { get; set; } = string.Empty;
        public Category Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime? DeliveredOn { get; set; }
    }
}
