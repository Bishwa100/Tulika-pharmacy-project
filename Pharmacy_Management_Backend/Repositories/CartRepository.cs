using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Backend.Models.Enums;

namespace Pharmacy_Management_Backend.Repositories
{
    public class CartRepository : ICartRepository
    {
        private readonly PharmacyDbContext _context;

        public CartRepository(PharmacyDbContext context)
        {
            _context = context;
        }

        public async Task AddToCartAsync(Guid customerId, Guid medicineId, int quantity)
        {
            var medicine = await _context.Medicines.FindAsync(medicineId);
            if (medicine == null)
                throw new Exception("Medicine not found");

            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.Status == CartStatus.Open);

            if (cart == null)
            {
                cart = new Cart
                {
                    CartId = Guid.NewGuid(),
                    CustomerId = customerId,
                    Status = CartStatus.Open,
                    OverallPrice = 0
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var cartItem = await _context.CartDetails
                .FirstOrDefaultAsync(cd => cd.CartId == cart.CartId && cd.MedicineId == medicineId);

            if (cartItem == null)
            {
                cartItem = new CartDetails
                {
                    CartDetailsId = Guid.NewGuid(),
                    CartId = cart.CartId,
                    MedicineId = medicineId,
                    Price = medicine.Price,
                    Quantity = quantity
                };
                _context.CartDetails.Add(cartItem);
            }
            else
            {
                cartItem.Quantity += quantity;
            }

            cart.OverallPrice = await _context.CartDetails
                .Where(cd => cd.CartId == cart.CartId)
                .SumAsync(cd => cd.Price * cd.Quantity);

            await _context.SaveChangesAsync();
        }

        public async Task<CartResponseDto?> GetCartAsync(Guid customerId)
        {
            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.Status == CartStatus.Open);

            if (cart == null)
                return null;

            var items = await _context.CartDetails
                .Include(cd => cd.Medicine)
                .Where(cd => cd.CartId == cart.CartId)
                .Select(cd => new CartItemResponseDto
                {
                    MedicineName = cd.Medicine.medicineName,
                    Price = cd.Price,
                    Quantity = cd.Quantity
                })
                .ToListAsync();

            return new CartResponseDto
            {
                CartId = cart.CartId,
                CustomerId = cart.CustomerId,
                TotalPrice = cart.OverallPrice,
                Items = items
            };
        }

        public async Task RemoveItemAsync(Guid customerId, Guid medicineId)
        {
            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.Status == CartStatus.Open);

            if (cart == null)
                throw new Exception("Cart not found");

            var item = await _context.CartDetails
                .FirstOrDefaultAsync(cd => cd.CartId == cart.CartId && cd.MedicineId == medicineId);

            if (item == null)
                throw new Exception("Item not found");

            _context.CartDetails.Remove(item);

            cart.OverallPrice = await _context.CartDetails
                .Where(cd => cd.CartId == cart.CartId)
                .SumAsync(cd => cd.Price * cd.Quantity);

            await _context.SaveChangesAsync();
        }
        public async Task<bool> IsMedicineInAnyCartAsync(Guid medicineId)
        {
            // This checks if any record exists in the CartItems table with this MedicineId
            return await _context.CartDetails.AnyAsync(ci => ci.MedicineId == medicineId);
        }
    }
}
