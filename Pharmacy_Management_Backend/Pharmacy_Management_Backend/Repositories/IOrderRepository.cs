using System;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrderWithPrescriptionAsync(Order order);
        Task<Order> GetOrderByIdAsync(Guid orderId);
        Task<List<OrderDetails>> GetOrderDetailsByOrderIdAsync(Guid orderId);
        Task<List<Order>> GetOrdersByCustomerAsync(Guid customerId);
        Task<bool> UpdateOrderStatusAsync(Guid orderId, OrderStatus status);
        // Inside IOrderRepository.cs
        Task<Order> CreateOrderFromValidatedPrescription(Guid customerId, List<CartDetails> cartItems);
    }
}