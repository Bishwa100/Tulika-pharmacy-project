using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using Pharmacy_Management_Backend.Data;

using Pharmacy_Management_Backend.Models;

using Pharmacy_Management_Backend.Models.DTO;

using Pharmacy_Management_Backend.Models.Enums;

using Pharmacy_Management_Backend.Repositories;

namespace Pharmacy_Management_Backend.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class OrderController : ControllerBase

    {

        private readonly IOrderRepository _orderRepo;

        private readonly PharmacyDbContext _context;

        public OrderController(PharmacyDbContext context, IOrderRepository orderRepo)

        {

            _orderRepo = orderRepo;

            _context = context;

        }

        [HttpPost]

        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)

        {

            var order = new Order

            {

                CustomerId = dto.CustomerId,

                IssuedDate = DateTime.Now,

                ExpectedDate = DateTime.Now.AddMinutes(1),


                Status = OrderStatus.Pending, // <--- FORCE STATUS TO 0 HERE

                OrderDetails = dto.Items.Select(i => new OrderDetails

                {

                    MedicineId = i.MedicineId,

                    quantity = i.Quantity,

                    Price = i.Price,

                    medicineName = i.MedicineName

                }).ToList()

            };

            await _orderRepo.CreateOrderWithPrescriptionAsync(order);

            return Ok(new { orderId = order.OrderId }); // Return the ID so frontend can use it

        }

        [HttpGet("{id:guid}")]

        public async Task<IActionResult> GetOrderById([FromRoute] Guid id)

        {

            var order = await _orderRepo.GetOrderByIdAsync(id);

            if (order == null) return NotFound();

            var dto = new GetOrderDto

            {

                OrderId = order.OrderId,

                CustomerId = order.CustomerId,

                IssuedDate = order.IssuedDate,

                ExpectedDelivery = order.ExpectedDate,

                Status = order.Status,

                TotalPrice = order.TotalPrice,

                Items = order.OrderDetails.Select(od => new GetOrderItemDto

                {

                    MedicineName = od.medicineName,

                    Category = od.Category,

                    Price = od.Price,

                    Quantity = od.quantity,

                    DeliveredOn = od.DeliveredOn

                }).ToList()

            };

            return Ok(dto);

        }

        [HttpGet("customer/{customerId:guid}")]

        public async Task<IActionResult> GetOrdersByCustomer([FromRoute] Guid customerId)

        {

            var orders = await _orderRepo.GetOrdersByCustomerAsync(customerId);

            var dto = orders.Select(order => new GetOrderDto

            {

                OrderId = order.OrderId,

                CustomerId = order.CustomerId,

                IssuedDate = order.IssuedDate,

                ExpectedDelivery = order.ExpectedDate,

                Status = order.Status,

                TotalPrice = order.TotalPrice,

                Items = order.OrderDetails.Select(od => new GetOrderItemDto

                {

                    MedicineName = od.medicineName,

                    Category = od.Category,

                    Price = od.Price,

                    Quantity = od.quantity,

                    DeliveredOn = od.DeliveredOn

                }).ToList()

            }).ToList(); // Added missing closing parenthesis and ToList()

            return Ok(dto);

        }



        [HttpPut("status/{orderId:guid}")]

        public async Task<IActionResult> UpdateOrderStatus([FromRoute] Guid orderId, [FromQuery] int status)

        {

            var order = await _context.Orders

                .Include(o => o.OrderDetails)

                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null) return NotFound();

            order.Status = (OrderStatus)status;

            // If marked as Delivered (3), set the actual DeliveredOn date for all items

            if (status == 3)

            {

                foreach (var detail in order.OrderDetails)

                {

                    detail.DeliveredOn = DateTime.Now;

                }

            }

            // If just Paid/Processing (2), ensure ExpectedDate is set if it wasn't already

            else if (status == 2 && order.ExpectedDate == default)
            {
                // Set ExpectedDate to 1 minute after the order was placed
                order.ExpectedDate = order.IssuedDate.AddMinutes(1);

                // Also set DeliveredOn for each item to 1 minute after IssuedDate
                foreach (var detail in order.OrderDetails)
                {
                    detail.DeliveredOn = order.IssuedDate.AddMinutes(1);
                }
            }

            //else if (status == 2 && order.ExpectedDate == default)
            //{
            //    order.ExpectedDate = DateTime.Now.AddDays(0);
            //}


            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Order status updated to {(OrderStatus)status}" });

        }

    }

}
