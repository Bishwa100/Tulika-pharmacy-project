using Pharmacy_Management_Backend.Models;

public interface IPharmacistRepository
{
    Task<Pharmacist> CreateAsync(Pharmacist pharmacist);
    Task<Pharmacist?> GetByEmailAsync(string email);
}