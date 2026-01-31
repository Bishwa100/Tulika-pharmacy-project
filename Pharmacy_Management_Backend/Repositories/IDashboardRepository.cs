using Pharmacy_Management_Backend.Models.DTO;

public interface IDashboardRepository
{
    Task<AdminDashboardDto> GetAdminStatsAsync();
    Task<List<CategorySalesDto>> GetSalesByCategoryAsync();

}