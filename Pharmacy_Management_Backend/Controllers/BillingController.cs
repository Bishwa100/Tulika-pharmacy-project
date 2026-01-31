using System;

using Microsoft.AspNetCore.Mvc;

using Pharmacy_Management_Backend.Models;

using Pharmacy_Management_Backend.Models.DTO;

using Pharmacy_Management_Backend.Models.Enums;

using Pharmacy_Management_Backend.Repositories;

namespace Pharmacy_Management_Backend.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class BillingController : ControllerBase

    {

        private readonly IBillingRepository _billingRepository;

        private readonly IPaymentRepository _paymentRepo;

        public BillingController(IBillingRepository billingRepository, IPaymentRepository paymentRepo)

        {

            _billingRepository = billingRepository;

            _paymentRepo = paymentRepo;

        }

        // GET: api/Billing/{orderId}

        [HttpGet("{orderId:guid}")]

        public async Task<IActionResult> GetBillingDetails(Guid orderId)

        {

            var order = await _billingRepository.GetOrderWithDetailsAsync(orderId);

            if (order == null) return NotFound();

            var billingItems = order.OrderDetails.Select(detail => new BillingItemDto

            {

                MedicineName = detail.medicineName,

                Quantity = detail.quantity,

                Price = detail.Price,

                Total = detail.Price * detail.quantity

            }).ToList();

            var response = new BillingResponseDto

            {

                OrderId = orderId,

                Items = billingItems,

                OverallTotal = billingItems.Sum(x => x.Total)

            };

            return Ok(response);

        }

        // POST: api/Billing/process

        [HttpPost("process")]

        public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequestDto dto) //paymentrequest dto is frontend is sending data to it frombody json format request

        {

            var order = await _billingRepository.GetOrderWithDetailsAsync(dto.OrderId);

            if (order == null) return NotFound("Order not found.");

            // 1. Update Stock

            foreach (var detail in order.OrderDetails)

            {

                var medicine = await _billingRepository.GetMedicineByNameAsync(detail.medicineName);

                if (medicine != null)

                {

                    medicine.StockQuantity -= detail.quantity;

                    await _billingRepository.UpdateMedicineAsync(medicine);

                }

            }

            // 2. Save Payment Record

            var payment = new Payment

            {

                PaymentId = Guid.NewGuid(),

                OrderId = dto.OrderId,

                CustomerId = order.CustomerId,

                Amount = dto.Amount,

                PaymentDate = DateTime.Now,

                Status = "Completed",

                PaymentMethod = dto.PaymentMethod

            };

            await _paymentRepo.AddPaymentAsync(payment);

            // 3. Finalize Order Logic

            // Set status to Processing (e.g., Status 2)

            order.Status = OrderStatus.Processing;

            // Set the delivery date to 3 days from now

            order.ExpectedDate = DateTime.Now.AddDays(3);

            await _billingRepository.UpdateOrderAsync(order);

            return Ok(new { Message = "Payment Successful", OrderId = order.OrderId });

        }

    }

}
