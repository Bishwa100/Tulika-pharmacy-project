using Microsoft.AspNetCore.Mvc;
using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.DTO;
using Pharmacy_Management_Backend.Repositories;

namespace Pharmacy_Management_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupportTicketController : ControllerBase
    {
        private readonly ISupportTicketRepository _repository;

        public SupportTicketController(ISupportTicketRepository repository)
        {
            _repository = repository;
        }

        // POST: api/SupportTicket
        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] SupportTicketCreateDto dto)
        {
            var ticket = new SupportTicket
            {
                TicketId = Guid.NewGuid(),
                UserId = dto.UserId,
                IssueDescription = dto.IssueDescription,
                TicketStatus = Models.Enums.TicketStatus.Open,
                CreatedDate = DateTime.UtcNow
            };

            await _repository.CreateTicketAsync(ticket);
            return Ok(ticket);
        }

        // GET: api/SupportTicket/user/{userId}
        [HttpGet("user/{userId:guid}")]
        public async Task<IActionResult> GetTicketsForUser(Guid userId)
        {
            var tickets = await _repository.GetTicketsForUserAsync(userId);

            var result = tickets.Select(t => new SupportTicketUserDto
            {
                TicketId = t.TicketId,
                UserId = t.UserId,
                IssueDescription = t.IssueDescription,
                Status = t.TicketStatus.ToString()
            });

            return Ok(result);
        }

        // GET: api/SupportTicket/pharmacist
        [HttpGet("pharmacist")]
        public async Task<IActionResult> GetTicketsForPharmacist()
        {
            var tickets = await _repository.GetTicketsForPharmacistAsync();

            var result = tickets.Select(t => new SupportTicketPharmacistDto
            {
                TicketId = t.TicketId,
                CustomerName = t.User?.Name ?? "Unknown",
                IssueDescription = t.IssueDescription,
                CreatedDate = t.CreatedDate,
                Action = t.TicketStatus.ToString()
            });

            return Ok(result);
        }

        // PATCH: api/SupportTicket/{ticketId}/resolve
        [HttpPatch("{ticketId:guid}/resolve")]
        public async Task<IActionResult> ResolveTicket(Guid ticketId)
        {
            var ticket = await _repository.GetTicketByIdAsync(ticketId);
            if (ticket == null)
                return NotFound($"Ticket {ticketId} not found.");

            ticket.TicketStatus = Models.Enums.TicketStatus.Resolved;
            ticket.ResolvedDate = DateTime.UtcNow;

            await _repository.UpdateTicketStatusAsync(ticket);

            return Ok(ticket);
        }
    }
}
