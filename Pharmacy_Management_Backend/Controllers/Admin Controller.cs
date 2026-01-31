using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Backend.Repositories;
using Pharmacy_Management_Backend.Helpers;

namespace Pharmacy_Management_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IPharmacistRepository _pharmacistRepository;

        public AdminController(IPharmacistRepository pharmacistRepository)
        {
            _pharmacistRepository = pharmacistRepository;
        }

        [HttpPost("add-pharmacist")]
        [Authorize(Roles = "Admin")] // Only the seeded admin can do this
        public async Task<IActionResult> AddPharmacist([FromBody] PharmacistRegisterDto dto)
        {
            var existing = await _pharmacistRepository.GetByEmailAsync(dto.Email);
            if (existing != null) return BadRequest("Pharmacist email already exists.");

            var pharmacist = new Pharmacist
            {
                PhId = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                Password = PasswordHasher.HashPassword(dto.Password), // Use your helper
                Phone = dto.Phone,
                Specialization = dto.Specialization,
                Status = Models.Enums.PharmacistStatus.Active
            };

            await _pharmacistRepository.CreateAsync(pharmacist);
            return Ok("Pharmacist added successfully by Admin.");
        }
    }
}