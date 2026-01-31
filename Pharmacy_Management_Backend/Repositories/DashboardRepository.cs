//using Microsoft.EntityFrameworkCore;

//using Pharmacy_Management_Backend.Data;

//using Pharmacy_Management_Backend.Models.DTO;

//namespace Pharmacy_Management_Backend.Repositories

//{

//    public class DashboardRepository : IDashboardRepository

//    {

//        private readonly PharmacyDbContext _context;

//        public DashboardRepository(PharmacyDbContext context)

//        {

//            _context = context;

//        }

//        public async Task<AdminDashboardDto> GetAdminStatsAsync()

//        {

//                // Counts users with the role "Customer"

//                //TotalCustomers = await _context.Users.CountAsync(u => u.Role == "Customer"),

//                //// Counts all records in Pharmacists table

//                //TotalPharmacists = await _context.Pharmacists.CountAsync(),

//                //// Counts total number of payment transactions

//                //TotalPaymentsCount = await _context.Payments.CountAsync(),

//                //// Sums the 'Amount' column from Payments table

//                //TotalRevenue = await _context.Payments.SumAsync(p => p.Amount)

//                //TotalCustomers = await _context.Users

//                //    .CountAsync(u => u.Role == "Customer"),

//                //// Count total registered pharmacists

//                //TotalPharmacists = await _context.Pharmacists.CountAsync(),

//                //// Count only successful payment transactions

//                //TotalPaymentsCount = await _context.Payments

//                //    .CountAsync(p => p.Status == "Completed"),

//                //// Sum the 'Amount' only for successful payments

//                //// Using ?? 0 to handle cases where there are no payments yet

//                //TotalRevenue = await _context.Payments

//                //    .Where(p => p.Status == "Completed")

//                //    .SumAsync(p => p.Amount)

//            // 1. Total Customers

//            var customers = await _context.Users

//                .CountAsync(u => u.Role == "Customer");

//            // 2. Total Pharmacists (Check if you want total or only 'Active' status)

//            var pharmacists = await _context.Pharmacists.CountAsync(p => p.Status == 0);

//            // 3. Total Payments (Successful only)

//            var paymentCount = await _context.Payments

//                .CountAsync(p => p.Status == "Completed" || p.Status == "Paid");

//            // 4. Total Revenue (Handling null with Cast to decimal?)

//            var revenue = await _context.Payments

//                .Where(p => p.Status == "Completed" || p.Status == "Paid")

//                .SumAsync(p => p.Amount);

//            return new AdminDashboardDto

//            {

//                TotalCustomers = customers,

//                TotalPharmacists = pharmacists,

//                TotalPaymentsCount = paymentCount,

//                TotalRevenue = revenue

//            };

//        }

//    }

//}


using Microsoft.EntityFrameworkCore;

using Pharmacy_Management_Backend.Data;

using Pharmacy_Management_Backend.Models.DTO;

namespace Pharmacy_Management_Backend.Repositories

{

    public class DashboardRepository : IDashboardRepository

    {

        private readonly PharmacyDbContext _context;

        public DashboardRepository(PharmacyDbContext context) => _context = context;

        // Existing logic for cards

        public async Task<AdminDashboardDto> GetAdminStatsAsync()

        {

            return new AdminDashboardDto

            {

                TotalCustomers = await _context.Users.CountAsync(u => u.Role == "Customer"),

                TotalPharmacists = await _context.Pharmacists.CountAsync(p => p.Status == 0),

                TotalPaymentsCount = await _context.Payments.CountAsync(p => p.Status == "Completed" || p.Status == "Paid"),

                TotalRevenue = await _context.Payments

                    .Where(p => p.Status == "Completed" || p.Status == "Paid")

                    .SumAsync(p => (decimal?)p.Amount) ?? 0

            };

        }

        // New logic for the chart

        // New logic for the chart

        public async Task<List<CategorySalesDto>> GetSalesByCategoryAsync()

        {

            return await _context.OrderDetails

                .GroupBy(od => od.Category)

                .Select(g => new CategorySalesDto

                {

                    // Explicitly cast g.Key to (int) to fix Error CS0019

                    CategoryName = (int)g.Key == 0 ? "Tablet" :

                                   (int)g.Key == 1 ? "Syrup" :

                                   (int)g.Key == 2 ? "Injection" : "Other",

                    TotalSales = g.Sum(od => od.Price * od.quantity)

                })

                .ToListAsync();

        }

    }

}
