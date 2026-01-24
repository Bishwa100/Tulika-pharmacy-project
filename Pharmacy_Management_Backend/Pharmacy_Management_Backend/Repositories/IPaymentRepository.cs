using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public interface IPaymentRepository
    {
        Task<IEnumerable<Payment>> GetCompletedPaymentsAsync();
        Task AddPaymentAsync(Payment payment);
    }
}
