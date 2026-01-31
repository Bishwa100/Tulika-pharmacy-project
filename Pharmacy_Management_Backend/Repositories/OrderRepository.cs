using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Controllers;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Backend.Models.Enums;
using System;
using System.IO.Pipelines;
using System.Security.Claims;

namespace Pharmacy_Management_Backend.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly PharmacyDbContext _context;
        private readonly IWebHostEnvironment _env;

        public OrderRepository(PharmacyDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // Inside OrderRepository.cs

        public async Task<Order> CreateOrderWithPrescriptionAsync(Order order)
        {
            // 1. Set Order Metadata
            order.IssuedDate = DateTime.UtcNow;
            order.ExpectedDate = DateTime.UtcNow.AddDays(2);
            order.Status = OrderStatus.Pending;

            // 2. Critical Fix: Ensure every detail has a unique ID and correct total calculation
            foreach (var detail in order.OrderDetails)
            {
                if (detail.OrderDetailsId == Guid.Empty)
                    detail.OrderDetailsId = Guid.NewGuid();
            }

            order.TotalPrice = order.OrderDetails.Sum(i => i.Price * i.quantity);

            // 3. Save to Database
            await _context.Orders.AddAsync(order);

            // You don't strictly need AddRangeAsync for OrderDetails if they are 
            // already inside the order.OrderDetails list; EF tracks them automatically.

            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order> GetOrderByIdAsync(Guid orderId)
        {
            return await _context.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        public async Task<List<OrderDetails>> GetOrderDetailsByOrderIdAsync(Guid orderId)
        {
            return await _context.OrderDetails
                .Where(od => od.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByCustomerAsync(Guid customerId)
        {
            return await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(Guid orderId, OrderStatus status)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
            if (order == null) return false;

            order.Status = status;

            if (status == OrderStatus.Delivered)
            {
                var items = await _context.OrderDetails.Where(od => od.OrderId == orderId).ToListAsync();
                foreach (var item in items)
                    item.DeliveredOn = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        // Change 'List<CartItem>' to 'List<CartDetails>'
        public async Task<Order> CreateOrderFromValidatedPrescription(Guid customerId, List<CartDetails> cartItems)
        {
            var order = new Order
            {
                OrderId = Guid.NewGuid(),
                CustomerId = customerId,
                IssuedDate = DateTime.UtcNow,
                ExpectedDate = DateTime.UtcNow.AddDays(2),
                Status = OrderStatus.Pending,
                OrderDetails = cartItems.Select(item => new OrderDetails
                {
                    OrderDetailsId = Guid.NewGuid(),
                    MedicineId = item.MedicineId,
                    // Since CartDetails doesn't have medicineName, 
                    // ensure you've loaded the Medicine object via .Include() in the service/controller
                    medicineName = item.Medicine?.medicineName ?? "Unknown",
                    Category = item.Medicine?.Category ?? 0,
                    Price = item.Price,
                    quantity = item.Quantity // Matches 'Quantity' from your CartDetails.cs
                }).ToList()
            };

            order.TotalPrice = order.OrderDetails.Sum(x => x.Price * x.quantity);

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;
        }
    }
}

