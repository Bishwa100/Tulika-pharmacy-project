using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pharmacy_Management_Backend.Data;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.Enums;
 
namespace Pharmacy_Management_Backend.Controllers
{
    [ApiController]
    [Route("api/cart")]
    public class CartController : ControllerBase
    {
        private readonly PharmacyDbContext _context;

        public CartController(PharmacyDbContext context)
        {
            _context = context;
        }

        // ============================
        // ADD / UPDATE ITEM IN CART
        // ============================
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(
            [FromQuery] Guid customerId,
            [FromQuery] Guid medicineId,
            [FromQuery] int quantity)
        {
            try
            {
                // 1. Verify Medicine Exists
                var medicine = await _context.Medicines.FindAsync(medicineId);
                if (medicine == null)
                    return NotFound($"Medicine ID {medicineId} not found.");

                // 2. Find or Create an "Open" Cart for this User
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
                    // Save now to generate the CartId for the details foreign key
                    await _context.SaveChangesAsync();
                }

                // 3. Check if the medicine is already in the cart
                var cartItem = await _context.CartDetails
                    .FirstOrDefaultAsync(cd => cd.CartId == cart.CartId && cd.MedicineId == medicineId);

                if (cartItem != null)
                {
                    // Update quantity
                    cartItem.Quantity += quantity;

                    // If quantity becomes 0 or less, remove the row
                    if (cartItem.Quantity <= 0)
                    {
                        _context.CartDetails.Remove(cartItem);
                    }
                    else
                    {
                        _context.CartDetails.Update(cartItem);
                    }
                }
                else if (quantity > 0)
                {
                    // Add new item to CartDetails
                    var newItem = new CartDetails
                    {
                        CartDetailsId = Guid.NewGuid(),
                        CartId = cart.CartId,
                        MedicineId = medicineId,
                        Price = medicine.Price,
                        Quantity = quantity
                    };
                    _context.CartDetails.Add(newItem);
                }

                // 4. Save changes to CartDetails
                await _context.SaveChangesAsync();

                // 5. Recalculate Overall Price of the Cart
                var newTotal = await _context.CartDetails
                    .Where(cd => cd.CartId == cart.CartId)
                    .SumAsync(cd => cd.Price * cd.Quantity);

                cart.OverallPrice = newTotal;
                _context.Carts.Update(cart);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Cart updated", total = newTotal });
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException?.Message ?? ex.Message;
                return BadRequest($"Database Error: {innerMsg}");
            }
        }

        // ============================
        // GET CART DETAILS
        // ============================
        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCart(Guid customerId)
        {
            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.Status == CartStatus.Open);

            if (cart == null)
                return NotFound("No active cart found.");

            var items = await _context.CartDetails
                .Include(cd => cd.Medicine)
                .Where(cd => cd.CartId == cart.CartId)
                .Select(cd => new
                {
                    cd.MedicineId,
                    cd.Medicine.medicineName,
                    cd.Medicine.ImagePath,
                    cd.Price,
                    cd.Quantity,
                    // ADD THIS LINE: Pull the stock from the joined Medicine table
                    StockQuantity = cd.Medicine.StockQuantity
                })
                .ToListAsync();

            return Ok(new
            {
                TotalPrice = cart.OverallPrice,
                Items = items
            });
        }
        // ============================
        // REMOVE ITEM FROM CART
        // ============================
        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveItem(
            [FromQuery] Guid customerId,
            [FromQuery] Guid medicineId)
        {
            var cart = await _context.Carts
                .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.Status == CartStatus.Open);

            if (cart == null) return NotFound("Cart not found");

            var item = await _context.CartDetails
                .FirstOrDefaultAsync(cd => cd.CartId == cart.CartId && cd.MedicineId == medicineId);

            if (item != null)
            {
                _context.CartDetails.Remove(item);
                await _context.SaveChangesAsync();

                // Update total after removal
                cart.OverallPrice = await _context.CartDetails
                    .Where(cd => cd.CartId == cart.CartId)
                    .SumAsync(cd => cd.Price * cd.Quantity);

                await _context.SaveChangesAsync();
            }

            return Ok("Item removed");
        }

        [HttpDelete("clear/{customerId}")]
        public async Task<IActionResult> ClearCart(Guid customerId)
        {
            await _context.Carts
                .Where(c => c.CustomerId == customerId)
                .ExecuteDeleteAsync(); // Directly sends "DELETE FROM Carts WHERE CustomerId = ..."

            return Ok();
        }
    }
}