namespace Pharmacy_Management_Backend.Models.DTO
{
    public class PaymentHistoryDto
    {
        public Guid OrderId { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; } // Completed
        public string PaymentMethod { get; set; }
    }
}