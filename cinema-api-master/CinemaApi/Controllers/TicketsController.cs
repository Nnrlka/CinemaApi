using CinemaApi.Data;
using CinemaApi.Models;
using CinemaApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace CinemaApi.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly CinemaDbContext _db;

    public TicketsController(CinemaDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public IActionResult BuyTicket(CreateTicketDto dto)
    {
        var sessionExists = _db.Sessions.Any(session => session.Id == dto.SessionId);

        if (!sessionExists)
        {
            return NotFound("Session not found");
        }

        var seatAlredySold = _db.Tickets.Any(ticket => ticket.SessionId == dto.SessionId && ticket.SeatNumber == dto.SeatNumber);

        if (seatAlredySold)
        {
            return BadRequest("This seat is already sold");
        }

        var ticket = new Ticket
        {
            SessionId = dto.SessionId,
            CustomerName = dto.CustomerName,
            SeatNumber = dto.SeatNumber,
        };

        _db.Tickets.Add(ticket);
        _db.SaveChanges();

        return Created("", ticket);
    }


    // Получение всех билетов - GET /api/tickets

    public IActionResult GetTickets()
    {
        return Ok(_db.Tickets.ToList());
    }


    //delete удаление билета по id
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTicket(int? id)
    {
        if (id == null) return NotFound();

        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket == null) return NotFound();

        _db.Tickets.Remove(ticket);
        await _db.SaveChangesAsync();

        return NoContent();
    }

}