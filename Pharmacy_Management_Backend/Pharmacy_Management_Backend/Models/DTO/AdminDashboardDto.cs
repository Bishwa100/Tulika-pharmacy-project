//namespace Pharmacy_Management_Backend.Models.DTO

//{

//    public class AdminDashboardDto

//    {

//        public int TotalCustomers { get; set; }

//        public int TotalPharmacists { get; set; }

//        public int TotalPaymentsCount { get; set; }

//        public decimal TotalRevenue { get; set; }

//    }

//}

namespace Pharmacy_Management_Backend.Models.DTO

{

    public class AdminDashboardDto

    {

        public int TotalCustomers { get; set; }

        public int TotalPharmacists { get; set; }

        public int TotalPaymentsCount { get; set; }

        public decimal TotalRevenue { get; set; }

        // New property for the chart data

        public List<CategorySalesDto> SalesByCategory { get; set; } = new List<CategorySalesDto>();

    }

    public class CategorySalesDto

    {

        public string CategoryName { get; set; } = string.Empty;

        public decimal TotalSales { get; set; }

    }

}
