using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public interface IBillingRepository
    {
        Task<Order?> GetOrderWithDetailsAsync(Guid orderId);
        Task<Medicine?> GetMedicineByNameAsync(string name);
        Task UpdateMedicineAsync(Medicine medicine);
        Task UpdateOrderAsync(Order order);
    }
}
