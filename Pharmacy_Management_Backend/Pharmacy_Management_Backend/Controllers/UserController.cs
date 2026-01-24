using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pharmacy_Management_Backend.Helpers;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Backend.Repositories;

namespace Pharmacy_Management_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // ==========================================================
        // POST: api/User
        // Create Customer (Public / Admin)
        // ==========================================================
        
        // ==========================================================
        // GET: api/User/{id}
        // Admin only
        // ==============================================
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(new
            {
                user.CustomerId,
                user.Name,
                user.Email,
                user.Phone,
                user.Address
            });
        }

        // ==========================================================
        // GET: api/User/Profile
        // Logged-in Customer
        // ==========================================================
        [HttpGet("Profile")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var user = await _userRepository.GetByIdAsync(Guid.Parse(userId));
            if (user == null)
                return NotFound();

            return Ok(new
            {
                user.CustomerId,
                user.Name,
                user.Email,
                user.Phone,
                user.Address
            });
        }

        // ==========================================================
        // PUT: api/User/Profile
        // Logged-in Customer (Update Phone, Address, Password)
        // ==========================================================
        [HttpPut("Profile")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> UpdateProfile(UpdateUserProfileDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            var existingUser = await _userRepository.GetByIdAsync(Guid.Parse(userId));
            if (existingUser == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                existingUser.Phone = dto.PhoneNumber;

            if (!string.IsNullOrWhiteSpace(dto.Address))
                existingUser.Address = dto.Address;

            if (!string.IsNullOrWhiteSpace(dto.Password))
                existingUser.Password = PasswordHasher.HashPassword(dto.Password);

            await _userRepository.UpdateAsync(existingUser.CustomerId, existingUser);

            return Ok("Profile updated successfully");
        }
    }
}
