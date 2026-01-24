using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Repositories
{
    public class PrescriptionRepository : IPrescriptionRepository
    {
        private readonly PharmacyDbContext _context;

        public PrescriptionRepository(PharmacyDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Prescription prescription)
        {
            Console.WriteLine("Saving Prescription");
            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Prescription>> GetAllPrescriptionsAsync()
        {
            // We use Include to get the Customer (User) Name
            return await _context.Prescriptions
                .Include(p => p.User)
                .Where(p=>p.Status==PrescriptionStatus.Pending)
                .OrderByDescending(p => p.IssuedDate)
                .ToListAsync();
        }
        public async Task<Prescription?> GetLatestByCustomerAsync(Guid customerId)
        {
            return await _context.Prescriptions
                .Where(p => p.CustomerId == customerId)
                .OrderByDescending(p => p.IssuedDate)
                .FirstOrDefaultAsync();
        }
        public async Task<Prescription?> GetByIdAsync(Guid id)
        {
            return await _context.Prescriptions
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);
        }

        public async Task<bool> UpdateStatusAsync(Guid id, PrescriptionStatus status, Guid pharmacistId)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription == null) return false;

            prescription.Status = status;
            prescription.PhId = pharmacistId; // Track which pharmacist did the action

            await _context.SaveChangesAsync();
            return true;
        }
    }
}