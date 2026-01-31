namespace Pharmacy_Management_Backend.Models.Enums
{
    public enum OrderStatus
    {
        Pending = 0,    // Displayed in "Active Orders"
        Confirmed = 1,
        Processing = 2,
        Delivered = 3,  // Displayed in "Order History"
        Cancelled = 4   // This resolves the CS0117 Error
    }
}
