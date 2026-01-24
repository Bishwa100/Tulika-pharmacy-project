using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Data
{
    public class PharmacyDbContext : DbContext
    {
        public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Pharmacist> Pharmacists { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartDetails> CartDetails { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ================= UNIQUE CONSTRAINTS =================
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Pharmacist>().HasIndex(p => p.Email).IsUnique();

            // ================= DECIMAL PRECISION =================
            modelBuilder.Entity<Medicine>().Property(m => m.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Cart>().Property(c => c.OverallPrice).HasPrecision(18, 2);
            modelBuilder.Entity<CartDetails>().Property(cd => cd.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.TotalPrice).HasPrecision(18, 2);
            modelBuilder.Entity<OrderDetails>().Property(od => od.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 2);

            // ================= RELATIONSHIPS =================

            // USER → CART
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // CART → CART DETAILS
            // This matches your updated Cart model perfectly
            modelBuilder.Entity<CartDetails>()
                .HasOne(cd => cd.Cart)
                .WithMany(c => c.CartDetails)
                .HasForeignKey(cd => cd.CartId)
                .OnDelete(DeleteBehavior.Cascade);
            // MEDICINE → CART DETAILS
            modelBuilder.Entity<CartDetails>()
                .HasOne(cd => cd.Medicine)
                .WithMany()
                .HasForeignKey(cd => cd.MedicineId)
                .OnDelete(DeleteBehavior.Restrict);

            // USER → ORDER
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // ORDER → ORDER DETAILS (Consolidated)
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderDetails)
                .WithOne(od => od.Order)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // USER → PAYMENT
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // SUPPORT TICKETS
            modelBuilder.Entity<SupportTicket>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SupportTicket>()
                .HasOne(s => s.Pharmacist)
                .WithMany()
                .HasForeignKey(s => s.PhId)
                .OnDelete(DeleteBehavior.SetNull);

            // PRESCRIPTIONS
            modelBuilder.Entity<Prescription>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Prescription>()
                .HasOne(p => p.Pharmacist)
                .WithMany()
                .HasForeignKey(p => p.PhId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // Enum Conversion for PrescriptionStatus
            modelBuilder.Entity<Prescription>()
                .Property(p => p.Status)
                .HasConversion(
                    v => v.ToString(),
                    v => (PrescriptionStatus)Enum.Parse(typeof(PrescriptionStatus), v));
        }
    }
}