using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Pharmacy_Management_Backend.Data
{
    public class PharmacyAuthDbContext : IdentityDbContext
    {
        public PharmacyAuthDbContext(DbContextOptions<PharmacyAuthDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===================== ROLE IDS (YOU CAN CHANGE GUIDS) =====================
            var adminRoleId = "80b5d92e-ffc1-49e8-bd4c-d8cf59abaea6";
            var pharmacistRoleId = "3819a3c5-c7af-49cf-a081-c403ed5bd10b";
            var customerRoleId = "954fdded-3f46-463a-b4fd-ec7f55820eca";
            var adminUserId = "a1b2c3d4-e5f6-47a8-b9c0-d1e2f3a4b5c6";

            var roles = new List<IdentityRole>
    {
        new IdentityRole { Id = adminRoleId, Name = "Admin", NormalizedName = "ADMIN" },
        new IdentityRole { Id = pharmacistRoleId, Name = "Pharmacist", NormalizedName = "PHARMACIST" },
        new IdentityRole { Id = customerRoleId, Name = "Customer", NormalizedName = "CUSTOMER" }
    };
            modelBuilder.Entity<IdentityRole>().HasData(roles);

            // 2. Seed Admin User (Identity)
            var adminUser = new IdentityUser
            {
                Id = adminUserId,
                UserName = "tamilselvankrishnan@gmail.com",
                NormalizedUserName = "TAMILSELVANKRISHNAN@GMAIL.COM",
                Email = "tamilselvankrishnan@gmail.com",
                NormalizedEmail = "TAMILSELVANKRISHNAN@GMAIL.COM",
                EmailConfirmed = true
            };

            // Set Password: Admin@2004
            var ph = new PasswordHasher<IdentityUser>();
            adminUser.PasswordHash = ph.HashPassword(adminUser, "Admin@2004");

            modelBuilder.Entity<IdentityUser>().HasData(adminUser);

            // 3. Bind Admin User to Admin Role
            modelBuilder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                RoleId = adminRoleId,
                UserId = adminUserId
            });
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        {

            optionsBuilder.ConfigureWarnings(w =>

           w.Ignore(RelationalEventId.PendingModelChangesWarning));

        }

    }
}
