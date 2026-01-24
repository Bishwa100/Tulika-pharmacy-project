
using System;
using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public class OrderDetailsRepository : IOrderDetailsRepository
    {
        private readonly PharmacyDbContext _context;

        public OrderDetailsRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderDetails>> GetByOrderIdAsync(Guid orderId)
        {
            return await _context.OrderDetails
                                 .Where(od => od.OrderId == orderId)
                                 .ToListAsync();
        }

        public async Task<List<OrderDetails>> GetOrderDetailsWithMedicineAsync(Guid orderId)
        {
            return await _context.OrderDetails
                         .Include(od => od.Order)
                         .Include(od => od.Medicine)
                         .Where(od => od.OrderId == orderId)
                         .ToListAsync();
        }
    }
}

