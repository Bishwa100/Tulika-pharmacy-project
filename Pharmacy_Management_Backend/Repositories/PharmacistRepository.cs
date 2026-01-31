using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public class PharmacistRepository : IPharmacistRepository
    {
        private readonly PharmacyDbContext _context;
        public PharmacistRepository(PharmacyDbContext context) => _context = context;

        public async Task<Pharmacist> CreateAsync(Pharmacist pharmacist)
        {
            await _context.Pharmacists.AddAsync(pharmacist);
            await _context.SaveChangesAsync();
            return pharmacist;
        }

        public async Task<Pharmacist?> GetByEmailAsync(string email)
            => await _context.Pharmacists.FirstOrDefaultAsync(p => p.Email == email);
    }
}
