////using Microsoft.AspNetCore.Authorization;

////using Microsoft.AspNetCore.Mvc;

////using Pharmacy_Management_Backend.Repositories;

////namespace Pharmacy_Management_Backend.Controllers

////{

////    [Route("api/[controller]")]

////    [ApiController]

////    [Authorize(Roles = "Admin")]

////    public class AdminDashboardController : ControllerBase

////    {

////        private readonly IDashboardRepository _dashboardRepo;

////        public AdminDashboardController(IDashboardRepository dashboardRepo)

////        {

////            _dashboardRepo = dashboardRepo;

////        }

////        [HttpGet("stats")]

////        public async Task<IActionResult> GetStats()

////        {

////            var stats = await _dashboardRepo.GetAdminStatsAsync();

////            return Ok(stats);

////        }

////    }

////}


//using Microsoft.AspNetCore.Authorization;

//using Microsoft.AspNetCore.Mvc;

//using Pharmacy_Management_Backend.Repositories;

//namespace Pharmacy_Management_Backend.Controllers

//{

//    [Route("api/[controller]")]

//    [ApiController]

//    [Authorize(Roles = "Admin")]

//    public class AdminDashboardController : ControllerBase

//    {

//        private readonly IDashboardRepository _dashboardRepo;

//        public AdminDashboardController(IDashboardRepository dashboardRepo)

//        {

//            _dashboardRepo = dashboardRepo;

//        }

//        [HttpGet("stats")]

//        public async Task<IActionResult> GetStats()

//        {

//            var stats = await _dashboardRepo.GetAdminStatsAsync();

//            return Ok(stats);

//        }

//    }

//}

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Pharmacy_Management_Backend.Repositories;

namespace Pharmacy_Management_Backend.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    // [Authorize(Roles = "Admin")] // Keep this commented out until you verify the chart works

    public class AdminDashboardController : ControllerBase

    {

        private readonly IDashboardRepository _dashboardRepo;

        public AdminDashboardController(IDashboardRepository dashboardRepo)

        {

            _dashboardRepo = dashboardRepo;

        }

        // Endpoint for the top 4 cards

        [HttpGet("stats")]

        public async Task<IActionResult> GetStats()

        {

            var stats = await _dashboardRepo.GetAdminStatsAsync();

            return Ok(stats);

        }

        // ADD THIS: New endpoint for the Sales Category Chart

        [HttpGet("category-sales")]

        public async Task<IActionResult> GetCategorySales()

        {

            var chartData = await _dashboardRepo.GetSalesByCategoryAsync();

            return Ok(chartData);

        }

    }

}
