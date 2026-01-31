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
                PatientName=dto.PatientName,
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
        [Authorize(Roles = "Pharmacist,Customer")]
        public async Task<IActionResult> GetPrescriptionById(Guid id)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PrescriptionId == id);

            if (prescription == null) return NotFound();

            // 1. First, try to get medicines from OrderDetails (for already Validated prescriptions)
            var medicines = await _context.OrderDetails
                .Include(od => od.Medicine)
                .Where(od => od.Order.PrescriptionId == id)
                .Select(m => new
                {
                    MedicineName = m.medicineName, // Matches frontend property
                    Quantity = m.quantity
                }).ToListAsync();

            // 2. FALLBACK: If no order exists, it's still "Pending", so get medicines from the Customer's Cart
            if (medicines == null || !medicines.Any())
            {
                medicines = await _context.CartDetails
                    .Include(cd => cd.Medicine)
                    .Include(cd => cd.Cart)
                    .Where(cd => cd.Cart.CustomerId == prescription.CustomerId)
                    .Select(m => new
                    {
                        MedicineName = m.Medicine.medicineName,
                        Quantity = m.Quantity
                    }).ToListAsync();
            }

            return Ok(new
            {
                PrescriptionId = prescription.PrescriptionId,
                PatientName = prescription.PatientName ?? "Unknown",
                DoctorName = prescription.DoctorName,
                IssuedDate = prescription.IssuedDate,
                Status = prescription.Status.ToString(),
                ImagePath = prescription.ImagePath,
                Medicines = medicines // This will now contain either Cart or Order items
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
                PatientName = p.PatientName ?? "Unknown",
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
                PatientName = prescription.PatientName ?? "Unknown",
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
                        // IMPORTANT: Ensure your IOrderRepository method accepts PrescriptionId
                        // OR set it manually if you have access to the created order object
                        await _orderRepo.CreateOrderFromValidatedPrescription(prescription.CustomerId, cartItems);

                        // Manually link the latest order to this prescription if the repo doesn't do it
                        var latestOrder = await _context.Orders
                            .Where(o => o.CustomerId == prescription.CustomerId)
                            .OrderByDescending(o => o.IssuedDate)
                            .FirstOrDefaultAsync();

                        if (latestOrder != null)
                        {
                            latestOrder.PrescriptionId = id;
                            await _context.SaveChangesAsync();
                        }

                        _context.CartDetails.RemoveRange(cartItems);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            return Ok(new { Message = "Prescription validated and Order created." });
        }
    }
}
