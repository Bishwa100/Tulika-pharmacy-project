using System.ComponentModel.DataAnnotations;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Models.DTO
{
    public class GetOrderDto
    {
        public Guid OrderId { get; set; }
        public Guid CustomerId { get; set; }
       
        public DateTime IssuedDate { get; set; }
        public DateTime ExpectedDelivery { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalPrice { get; set; }
        
        public List<GetOrderItemDto> Items { get; set; }
    }
}
