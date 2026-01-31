using Pharmacy_Management_Backend.Models.Enums;

public interface IPrescriptionRepository
{
    Task AddAsync(Prescription prescription);
    Task<IEnumerable<Prescription>> GetAllPrescriptionsAsync();
    Task<Prescription?> GetLatestByCustomerAsync(Guid customerId);

    Task<Prescription?> GetByIdAsync(Guid id);
    Task<bool> UpdateStatusAsync(Guid id, PrescriptionStatus status, Guid pharmacistId);
}