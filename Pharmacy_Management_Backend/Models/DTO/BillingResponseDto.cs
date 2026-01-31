namespace Pharmacy_Management_Backend.Models.DTO
{
    public class BillingResponseDto
    {
        public Guid OrderId { get; set; }
        public List<BillingItemDto> Items { get; set; } = new();
        public decimal OverallTotal { get; set; }
    }
}
