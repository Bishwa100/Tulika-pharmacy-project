using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories
{
    public interface ISupportTicketRepository
    {
        Task<SupportTicket> CreateTicketAsync(SupportTicket ticket);
        Task<IEnumerable<SupportTicket>> GetTicketsForUserAsync(Guid userId);
        Task<IEnumerable<SupportTicket>> GetTicketsForPharmacistAsync();
        Task<SupportTicket?> GetTicketByIdAsync(Guid ticketId);
        Task UpdateTicketStatusAsync(SupportTicket ticket);
    }
}
