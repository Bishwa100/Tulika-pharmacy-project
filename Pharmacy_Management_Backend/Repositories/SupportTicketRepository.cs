using Microsoft.EntityFrameworkCore;

using Pharmacy_Management_Backend.Data;

using Pharmacy_Management_Backend.Models;

namespace Pharmacy_Management_Backend.Repositories

{

    public class SupportTicketRepository : ISupportTicketRepository

    {

        private readonly PharmacyDbContext _context;

        public SupportTicketRepository(PharmacyDbContext context)

        {

            _context = context;

        }

        public async Task<SupportTicket> CreateTicketAsync(SupportTicket ticket)

        {

            await _context.SupportTickets.AddAsync(ticket);

            await _context.SaveChangesAsync();

            return ticket;

        }

        public async Task<IEnumerable<SupportTicket>> GetTicketsForUserAsync(Guid userId)

        {

            return await _context.SupportTickets

                .Where(t => t.UserId == userId)

                .ToListAsync();

        }

        public async Task<IEnumerable<SupportTicket>> GetTicketsForPharmacistAsync()

        {

            return await _context.SupportTickets

                .Include(t => t.User)

                .ToListAsync();

        }

        public async Task<SupportTicket?> GetTicketByIdAsync(Guid ticketId)

        {

            return await _context.SupportTickets.FindAsync(ticketId);

        }

        public async Task UpdateTicketStatusAsync(SupportTicket ticket)

        {

            _context.SupportTickets.Update(ticket);

            await _context.SaveChangesAsync();

        }

    }

}

