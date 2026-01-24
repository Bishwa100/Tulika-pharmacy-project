using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using Pharmacy_Management_Backend.Data;

using Pharmacy_Management_Backend.Models.DTO;

using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Controllers

{

    [ApiController]

    [Route("api/pharmacist/dashboard")]

    public class PharmacistDashboardController : ControllerBase

    {

        private readonly PharmacyDbContext _context;

        public PharmacistDashboardController(PharmacyDbContext context)

        {

            _context = context;

        }

        // 1️⃣ Low Stock Medicines

        // GET: api/pharmacist/dashboard/low-stock

        [HttpGet("low-stock")]

        public async Task<IActionResult> GetLowStockMedicines()

        {

            var medicines = await _context.Medicines

                .Where(m => m.StockQuantity < 16)

                .Select(m => new LowStockMedicineDto

                {

                    MedicineId = m.MedicineId,

                    MedicineName = m.medicineName,

                    StockQuantity = m.StockQuantity

                })

                .ToListAsync();

            return Ok(medicines);

        }

        // 2️⃣ Pending / Rejected Prescriptions Count

        // GET: api/pharmacist/dashboard/prescriptions-summary

        // Inside PharmacistDashboardController.cs

        [HttpGet("prescriptions-summary")]

        public async Task<IActionResult> GetPrescriptionSummary()

        {

            var summary = new PrescriptionSummaryDto

            {

                // Change from _context.Orders to _context.Prescriptions to match the validation page

                PendingCount = await _context.Prescriptions

                    .CountAsync(p => p.Status == PrescriptionStatus.Pending),

                RejectedCount = await _context.Prescriptions

                    .CountAsync(p => p.Status == PrescriptionStatus.Rejected)

            };

            return Ok(summary);

        }

        // 4️⃣ Medicines Expiring Soon (Next 30 Days)

        // GET: api/pharmacist/dashboard/expiring-soon

        [HttpGet("expiring-soon")]

        public async Task<IActionResult> GetExpiringMedicines()

        {

            // Define your threshold (e.g., medicines expiring within the next 30 days)

            var thresholdDate = DateTime.Now.AddDays(7);

            var today = DateTime.Now;

            var medicines = await _context.Medicines

                .Where(m => m.ExpiryDate <= thresholdDate && m.ExpiryDate >= today)

                .Select(m => new

                {

                    MedicineId = m.MedicineId,

                    MedicineName = m.medicineName, // Note: using your lowercase field name from LowStock

                    ExpiryDate = m.ExpiryDate

                })

                .ToListAsync();

            return Ok(medicines);

        }

        // 3️⃣ Tickets to be Resolved

        // GET: api/pharmacist/dashboard/pending-tickets

        [HttpGet("pending-tickets")]

        public async Task<IActionResult> GetPendingTickets()

        {

            var tickets = await _context.SupportTickets

                .Include(t => t.User)

                .Where(t => t.TicketStatus == TicketStatus.Open)

                .Select(t => new PendingTicketDto

                {

                    TicketId = t.TicketId,

                    CustomerName = t.User.Name,

                    IssueDescription = t.IssueDescription,

                    CreatedDate = t.CreatedDate

                })

                .ToListAsync();

            return Ok(tickets);

        }

    }

}

