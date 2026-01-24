using System;
using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly PharmacyDbContext _context;
        public UserRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> UpdateAsync(Guid id, User user)
        {
            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null) return null;

            existingUser.Phone = user.Phone ?? existingUser.Phone;
            existingUser.Address = user.Address ?? existingUser.Address;
            if (!string.IsNullOrWhiteSpace(user.Password))
                existingUser.Password = user.Password;

            await _context.SaveChangesAsync();
            return existingUser;
        }
    }
}
