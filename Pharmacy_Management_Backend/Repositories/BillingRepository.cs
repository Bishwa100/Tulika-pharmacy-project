using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public class BillingRepository : IBillingRepository
    {
        private readonly PharmacyDbContext _context;

        public BillingRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        // Fetch order with its order details
        public async Task<Order?> GetOrderWithDetailsAsync(Guid orderId)//order return order object
        {
            return await _context.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        // Fetch medicine by name
        public async Task<Medicine?> GetMedicineByNameAsync(string name)
        {
            return await _context.Medicines
                .FirstOrDefaultAsync(m => m.medicineName == name);
        }

        // Update medicine stock
        public async Task UpdateMedicineAsync(Medicine medicine)
        {
            _context.Medicines.Update(medicine);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateOrderAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }
    }
}
