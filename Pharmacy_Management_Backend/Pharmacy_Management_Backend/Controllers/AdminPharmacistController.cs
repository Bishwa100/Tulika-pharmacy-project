using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Mvc;

using Pharmacy_Management_Backend.Models;

using Pharmacy_Management_Backend.Models.DTO;

using Pharmacy_Management_Backend.Repositories;

using Pharmacy_Management_Backend.Helpers;

namespace Pharmacy_Management_Backend.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    [Authorize(Roles = "Admin")]

    public class AdminPharmacistController : ControllerBase

    {

        private readonly IPharmacistDashbordRepository _phRepo;

        public AdminPharmacistController(IPharmacistDashbordRepository phRepo)

        {

            _phRepo = phRepo;

        }

        [HttpGet]

        public async Task<IActionResult> GetAll()

        {

            var phs = await _phRepo.GetAllAsync();

            var response = phs.Select(p => new PharmacistResponseDto

            {

                PhId = p.PhId,

                Name = p.Name,

                Email = p.Email,

                Specialization = p.Specialization,

                Phone = p.Phone,

                Status = p.Status.ToString()

            });

            return Ok(response);

        }

        [HttpPut("{id}")]

        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePharmacistDto dto)

        {

            var ph = new Pharmacist

            {

                Name = dto.Name,

                Specialization = dto.Specialization,

                Phone = dto.Phone,

                Status = dto.Status

            };

            var updated = await _phRepo.UpdateAsync(id, ph);

            if (updated == null) return NotFound("Pharmacist not found");

            return Ok("Pharmacist updated successfully");

        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> Delete(Guid id)

        {

            var deleted = await _phRepo.DeleteAsync(id);

            if (!deleted) return NotFound("Pharmacist not found");

            return Ok("Pharmacist removed successfully");

        }

        [HttpPost]

        public async Task<IActionResult> Create([FromBody] PharmacistRegisterDto dto)

        {

            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ph = new Pharmacist

            {

                PhId = Guid.NewGuid(),

                Name = dto.Name,

                Email = dto.Email,

                Password = PasswordHasher.HashPassword(dto.Password), // Ideally, use a hasher here

                Specialization = dto.Specialization ?? "General",

                Phone = dto.Phone,

                Status = dto.Status, // Auto-mapped from DTO Enum

                Role = "Pharmacist"

            };

            try

            {

                var created = await _phRepo.CreateAsync(ph);

                return Ok(new { message = "Pharmacist added successfully", id = created.PhId });

            }

            catch (Exception ex)

            {

                return StatusCode(500, "Internal server error: " + ex.Message);

            }

        }

    }

}

