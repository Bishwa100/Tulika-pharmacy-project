using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Backend.Repositories;

namespace Pharmacy_Management_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class PaymentHistoryController : ControllerBase
    {
        private readonly IPaymentRepository _paymentRepo;

        public PaymentHistoryController(IPaymentRepository paymentRepo)
        {
            _paymentRepo = paymentRepo;
        }

        [HttpGet("completed")]
        public async Task<IActionResult> GetCompletedHistory()
        {
            var payments = await _paymentRepo.GetCompletedPaymentsAsync();

            var history = payments.Select(p => new PaymentHistoryDto
            {
                OrderId = p.OrderId,
                CustomerName = p.User?.Name ?? "Unknown",
                Email = p.User?.Email ?? "N/A",
                Phone = p.User?.Phone ?? "N/A",
                Amount = p.Amount,
                PaymentDate = p.PaymentDate,
                Status = p.Status,
                PaymentMethod = p.PaymentMethod.ToString()
            });

            return Ok(history);
        }
    }
}