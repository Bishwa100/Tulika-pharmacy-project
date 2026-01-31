using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public interface IMedicineRepository
    {
        Task<Medicine> CreateAsync(Medicine medicine);
        Task<List<Medicine>> GetAllAsync();
        Task<Medicine?> GetByIdAsync(Guid id);
        Task<Medicine?> UpdateAsync(Guid id, Medicine medicine);
        Task<bool> DeleteAsync(Guid id);
    }
}
