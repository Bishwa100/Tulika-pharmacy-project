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

            // Update fields
            existingUser.Name = user.Name ?? existingUser.Name;
            existingUser.Phone = user.Phone ?? existingUser.Phone;
            existingUser.Address = user.Address ?? existingUser.Address;

            // This is the critical line for your Forgot Password feature
            if (!string.IsNullOrWhiteSpace(user.Password))
            {
                existingUser.Password = user.Password;
            }

            await _context.SaveChangesAsync();
            return existingUser;
        }
        public async Task UpdatePasswordAsync(string email, string hashedPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user != null)
            {
                user.Password = hashedPassword;
                await _context.SaveChangesAsync();
            }
        }
    }
    }
