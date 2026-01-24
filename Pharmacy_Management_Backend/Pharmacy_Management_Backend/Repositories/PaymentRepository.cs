using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly PharmacyDbContext _context;

        public PaymentRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task AddPaymentAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Payment>> GetCompletedPaymentsAsync()
        {
            // Joining Payment with User to get contact details
            return await _context.Payments
                .Include(p => p.User)
                .Where(p => p.Status == "Completed")
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }
    }
}
