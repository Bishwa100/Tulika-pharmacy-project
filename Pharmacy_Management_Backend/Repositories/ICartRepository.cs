using Pharmacy_Management_Backend.Models.DTO;

namespace Pharmacy_Management_Backend.Repositories
{
    public interface ICartRepository
    {
        Task AddToCartAsync(Guid customerId, Guid medicineId, int quantity);
        Task<CartResponseDto?> GetCartAsync(Guid customerId);
        Task RemoveItemAsync(Guid customerId, Guid medicineId);
        Task<bool> IsMedicineInAnyCartAsync(Guid medicineId);
    }
}
