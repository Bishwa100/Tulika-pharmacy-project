using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public interface IPharmacistDashbordRepository
    {
        Task<IEnumerable<Pharmacist>> GetAllAsync();
        Task<Pharmacist?> GetByIdAsync(Guid id);
        Task<Pharmacist?> GetByEmailAsync(string email);
        Task<Pharmacist> CreateAsync(Pharmacist pharmacist);
        Task<Pharmacist?> UpdateAsync(Guid id, Pharmacist pharmacist);
        Task<bool> DeleteAsync(Guid id);
    }
}
