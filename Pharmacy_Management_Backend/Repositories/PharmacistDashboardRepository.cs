using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public class PharmacistDashboardRepository : IPharmacistDashbordRepository
    {
        private readonly PharmacyDbContext _db;
        public PharmacistDashboardRepository(PharmacyDbContext db) => _db = db;

        public async Task<IEnumerable<Pharmacist>> GetAllAsync() => await _db.Pharmacists.ToListAsync();

        public async Task<Pharmacist?> GetByIdAsync(Guid id) => await _db.Pharmacists.FindAsync(id);

        public async Task<Pharmacist?> GetByEmailAsync(string email)
            => await _db.Pharmacists.FirstOrDefaultAsync(p => p.Email == email);

        public async Task<Pharmacist> CreateAsync(Pharmacist pharmacist)
        {
            await _db.Pharmacists.AddAsync(pharmacist);
            await _db.SaveChangesAsync();
            return pharmacist;
        }

        public async Task<Pharmacist?> UpdateAsync(Guid id, Pharmacist pharmacist)
        {
            var existing = await _db.Pharmacists.FindAsync(id);
            if (existing == null) return null;

            existing.Name = pharmacist.Name;
            existing.Specialization = pharmacist.Specialization;
            existing.Phone = pharmacist.Phone;
            existing.Status = pharmacist.Status;

            await _db.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _db.Pharmacists.FindAsync(id);
            if (existing == null) return false;

            _db.Pharmacists.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
