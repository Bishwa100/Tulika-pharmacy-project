using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public class MedicineRepository : IMedicineRepository
    {
        private readonly PharmacyDbContext _context;

        public MedicineRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<Medicine> CreateAsync(Medicine medicine)
        {
            await _context.Medicines.AddAsync(medicine);
            await _context.SaveChangesAsync();
            return medicine;
        }

        public async Task<List<Medicine>> GetAllAsync()
        {
            return await _context.Medicines.ToListAsync();
        }

        public async Task<Medicine?> GetByIdAsync(Guid id)
        {
            return await _context.Medicines.FirstOrDefaultAsync(x => x.MedicineId == id);
        }

        public async Task<Medicine?> UpdateAsync(Guid id, Medicine medicine)
        {
            var existing = await _context.Medicines.FirstOrDefaultAsync(x => x.MedicineId == id);
            if (existing == null) return null;

            existing.Price = medicine.Price;
            existing.StockQuantity = medicine.StockQuantity;
            existing.ExpiryDate = medicine.ExpiryDate;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var medicine = await _context.Medicines.FirstOrDefaultAsync(x => x.MedicineId == id);
            if (medicine == null) return false;

            _context.Medicines.Remove(medicine);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
