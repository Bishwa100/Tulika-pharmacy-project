using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Backend.Repositories;

namespace Pharmacy_Management_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicineController : ControllerBase
    {
        private readonly IMedicineRepository _medicineRepository;
        private readonly IWebHostEnvironment _environment;

        public MedicineController(
            IMedicineRepository medicineRepository,
            IWebHostEnvironment environment)
        {
            _medicineRepository = medicineRepository;
            _environment = environment;
        }

        // ➕ Create Medicine (Admin / Pharmacist)
        [HttpPost]
        [Authorize(Roles = "Pharmacist")]

        public async Task<IActionResult> Create([FromForm] AddMedicineDto dto)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            // 3️⃣ Get extension
            var extension = Path.GetExtension(dto.ImageFile.FileName).ToLower();

            // 4️⃣ Validate extension
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest("Only JPG, PNG, and WEBP images are allowed");
            }
            var fileName = $"{Guid.NewGuid()}{extension}";
            var folderPath = Path.Combine(_environment.WebRootPath, "MedicineImages");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.ImageFile.CopyToAsync(stream);
            }

            var medicine = new Medicine
            {
                MedicineId = Guid.NewGuid(),
                medicineName = dto.MedicineName,
                Category = dto.Category,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ExpiryDate = dto.ExpiryDate,
                ImagePath = $"/MedicineImages/{fileName}"
            };

            await _medicineRepository.CreateAsync(medicine);
            return Ok(medicine);
        }

        // 📥 Get All Medicines
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var medicines = await _medicineRepository.GetAllAsync();
            return Ok(medicines);
        }

        // 📥 Get Medicine By ID
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var medicine = await _medicineRepository.GetByIdAsync(id);
            if (medicine == null) return NotFound();
            return Ok(medicine);
        }

        // ✏️ Update Medicine (Admin / Pharmacist)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<IActionResult> Update(Guid id, UpdateMedicineDto dto)
        {
            var updated = await _medicineRepository.UpdateAsync(id, new Medicine
            {
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                ExpiryDate = dto.ExpiryDate
            });

            if (updated == null) return NotFound();
            return Ok(updated);
        }

        // ❌ Delete Medicine (Admin only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Pharmacist")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _medicineRepository.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
