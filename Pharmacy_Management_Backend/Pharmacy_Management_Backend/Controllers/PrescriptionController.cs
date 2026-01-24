using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Backend.Models.Enums;
using Pharmacy_Management_Backend.Repositories;
using System.Security.Claims;

namespace Pharmacy_Management_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrescriptionController : ControllerBase
    {
        private readonly IPrescriptionRepository _prescriptionRepo;
        private readonly IOrderRepository _orderRepo; // Private field
        private readonly PharmacyDbContext _context;

        // The constructor MUST take IOrderRepository as a parameter
        public PrescriptionController(
            PharmacyDbContext context,
            IPrescriptionRepository prescriptionRepo,
            IOrderRepository orderRepo) // <--- This is the name the error was looking for
        {
            _context = context;
            _prescriptionRepo = prescriptionRepo;
            _orderRepo = orderRepo; // Assigning parameter to private field
        }

        [HttpPost("upload")]
        //[Authorize]
        public async Task<IActionResult> UploadPrescription([FromForm] PrescriptionDetailsDto dto)
        {
            Console.WriteLine("Upload");
            if (dto.ImageFile == null || dto.ImageFile.Length == 0)
                return BadRequest("Prescription file is required.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/prescriptions");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}_{dto.ImageFile.FileName}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.ImageFile.CopyToAsync(stream);
            }
            var prescription = new Prescription
            {
                PrescriptionId = Guid.NewGuid(), // The ID generated here
                CustomerId = dto.CustomerId,
                DoctorName = dto.DoctorName,
                IssuedDate = DateTime.UtcNow,
                Status = PrescriptionStatus.Pending,
                ImagePath = $"/prescriptions/{fileName}"
            };

            await _prescriptionRepo.AddAsync(prescription);

            // FIX: Send the ID back to the frontend
            return Ok(new
            {
                Message = "Prescription uploaded successfully",
                id = prescription.PrescriptionId
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPrescriptionById(Guid id)
        {
            var prescription = await _context.Prescriptions
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);

            if (prescription == null)
                return NotFound();

            var customerName = await _context.Users
                .Where(u => u.CustomerId == prescription.CustomerId)
                .Select(u => u.Name)
                .FirstOrDefaultAsync();

            var medicines = await (
                from cd in _context.CartDetails
                join m in _context.Medicines on cd.MedicineId equals m.MedicineId
                join c in _context.Carts on cd.CartId equals c.CartId
                where c.CustomerId == prescription.CustomerId
                select new
                {
                    MedicineName = m.medicineName,
                    Quantity = cd.Quantity
                }
            ).ToListAsync();

            return Ok(new
            {
                prescription.PrescriptionId,
                CustomerName = customerName ?? "Unknown",
                prescription.DoctorName,
                prescription.IssuedDate,
                Status = prescription.Status.ToString(),
                prescription.ImagePath,
                Medicines = medicines
            });
        }

        /// <summary>
        /// Gets all prescriptions with customer details.
        /// Access: Admin and Pharmacist only.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Pharmacist")]
        public async Task<IActionResult> GetAllPrescriptions()
        {
            var prescriptions = await _context.Prescriptions
                .Include(p => p.User)
                .OrderByDescending(p => p.IssuedDate)
                .ToListAsync();
            // Mapping to DTO for a clean API response
            var response = prescriptions.Select(p => new PrescriptionDetailsDto
            {
                PrescriptionId = p.PrescriptionId,
                CustomerName = p.User?.Name ?? "Unknown",
                DoctorName = p.DoctorName,
                IssuedDate = p.IssuedDate,
                Status = p.Status.ToString() // Converts Enum to String for frontend
            });

            return Ok(response);
        }
        [HttpGet("latest")]
        [Authorize(Roles = "Customer,Pharmacist")]
        public async Task<IActionResult> GetLatestPrescription([FromQuery] Guid customerId)
        {
            var prescription = await _prescriptionRepo
                .GetLatestByCustomerAsync(customerId);

            if (prescription == null)
                return NotFound();

            return Ok(new PrescriptionDetailsDto
            {
                PrescriptionId = prescription.PrescriptionId,
                CustomerName = prescription.User?.Name ?? "Unknown",
                DoctorName = prescription.DoctorName,
                IssuedDate = prescription.IssuedDate,
                Status = prescription.Status.ToString()
            });
        }
        /// <summary>
        /// Updates the status of a prescription (Validate/Reject).
        /// Access: Pharmacist only.
        /// </summary>
        /// <param name="id">The Prescription GUID</param>
        /// <param name="dto">Contains the Enum Status</param>
        [HttpPut("validate/{id}")]
        [Authorize(Roles = "Pharmacist")]
        public async Task<IActionResult> UpdatePrescriptionStatus(Guid id, [FromBody] UpdatePrescriptionStatusDto dto)
        {
            var pharmacistIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(pharmacistIdClaim, out Guid pharmacistId)) return Unauthorized();

            var isUpdated = await _prescriptionRepo.UpdateStatusAsync(id, dto.Status, pharmacistId);
            if (!isUpdated) return NotFound();

            // Trigger Order Creation if status is Validated
            if (dto.Status == PrescriptionStatus.Validated)
            {
                var prescription = await _prescriptionRepo.GetByIdAsync(id);
                if (prescription != null)
                {
                    var cartItems = await _context.CartDetails
                        .Include(cd => cd.Medicine)
                        .Include(cd => cd.Cart)
                        .Where(cd => cd.Cart.CustomerId == prescription.CustomerId)
                        .ToListAsync();

                    if (cartItems.Any())
                    {
                        // Use the injected _orderRepo here
                        await _orderRepo.CreateOrderFromValidatedPrescription(prescription.CustomerId, cartItems);

                        // Clear the cart
                        _context.CartDetails.RemoveRange(cartItems);
                        await _context.SaveChangesAsync();
                    }
                }
                
            }
            return Ok(new
            {
                Message = $"Prescription {dto.Status}.",
                
            });
        }
    }
}
