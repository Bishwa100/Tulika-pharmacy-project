using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public interface IOrderDetailsRepository
    {
        Task<List<OrderDetails>> GetByOrderIdAsync(Guid orderId);

        // New method
        Task<List<OrderDetails>> GetOrderDetailsWithMedicineAsync(Guid orderId);
    }
}
