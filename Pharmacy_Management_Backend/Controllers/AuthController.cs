using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Helpers;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Backend.Repositories;

namespace Pharmacy_Management_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly PharmacyDbContext _context;
        private readonly IUserRepository _userRepository;
        private readonly ITokenRepository _tokenRepository;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IPharmacistRepository _pharmacistRepository;

        public AuthController(
            PharmacyDbContext context,
            IUserRepository userRepository,
            ITokenRepository tokenRepository,
            UserManager<IdentityUser> userManager,
            IPharmacistRepository pharmacistRepository)
        {
            _context = context;
            _userRepository = userRepository;
            _tokenRepository = tokenRepository;
            _userManager = userManager;
            _pharmacistRepository = pharmacistRepository;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            var existing = await _userRepository.GetByEmailAsync(dto.Email);
            if (existing != null) return BadRequest("Email already registered");

            var user = new User
            {
                CustomerId = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                Password = PasswordHasher.HashPassword(dto.Password),
                Phone = dto.Phone,
                Address = dto.Address,
                Role = "Customer" // HARDCODED: Everyone who registers via this API is a Customer
            };

            await _userRepository.CreateAsync(user);
            return Ok("User registered successfully as Customer.");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            // 1. CHECK IDENTITY DB (Seeded Admin)
            var identityUser = await _userManager.FindByEmailAsync(dto.Email);
            if (identityUser != null && await _userManager.CheckPasswordAsync(identityUser, dto.Password))
            {
                var roles = await _userManager.GetRolesAsync(identityUser);
                var adminUser = new User
                {
                    Email = identityUser.Email,
                    Role = "Admin", // Explicitly set as Admin
                    CustomerId = Guid.Parse(identityUser.Id)
                };

                var token = _tokenRepository.CreateJWTToken(adminUser);
                return Ok(new LoginResponseDto { JwtToken = token, UserId = adminUser.CustomerId, Role = "Admin" });
            }

            // 2. CHECK PHARMACISTS TABLE
            // You'll need to inject IPharmacistRepository in the constructor
            var pharmacist = await _pharmacistRepository.GetByEmailAsync(dto.Email);

            if (pharmacist != null && PasswordHasher.VerifyPassword(dto.Password, pharmacist.Password))

            {

                // --- ADD THIS STATUS CHECK ---

                if (pharmacist.Status.ToString() != "Active")

                {

                    return Unauthorized("Your account is currently inactive. Please contact the administrator.");

                }

                // -----------------------------

                // We map Pharmacist to a User object just for the Token Repository to process it

                var phUser = new User

                {

                    CustomerId = pharmacist.PhId,

                    Email = pharmacist.Email,

                    Role = "Pharmacist"

                };

                var token = _tokenRepository.CreateJWTToken(phUser);

                return Ok(new LoginResponseDto { JwtToken = token, UserId = pharmacist.PhId, Role = "Pharmacist" });

            }

            // 3. CHECK REGULAR USERS TABLE (Customers)
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user != null && PasswordHasher.VerifyPassword(dto.Password, user.Password))
            {
                var token = _tokenRepository.CreateJWTToken(user);
                return Ok(new LoginResponseDto { JwtToken = token, UserId = user.CustomerId, Role = user.Role });
            }

            return Unauthorized("Invalid email or password");
        }

      
    }
}
