using CinemaApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionsController : ControllerBase
{
    private readonly CinemaDbContext _db;
    
    public SessionsController(CinemaDbContext db)
    {
        _db = db;
    }
    
    [HttpGet]
    public IActionResult GetSessions()
    {
        return Ok(_db.Sessions.ToList());
    }


    [HttpGet("{sessionId}/free-seats")]
    public async Task<IActionResult> GetFreeSeats(int sessionId)
    {
        var session = await _db.Sessions.FindAsync(sessionId);
        if (session == null)
            return NotFound();
        var occupiedSeats = await _db.Tickets
            .Where(t => t.SessionId == sessionId)
            .Select(t => t.SeatNumber)
            .ToListAsync();

        var totalSeats = session.TotalSeats;

        var freeSeats = new List<int>();
        for (int seat = 1; seat <= totalSeats; seat++)
        {
            if (!occupiedSeats.Contains(seat))
            {
                freeSeats.Add(seat);
            }
        }
        return Ok(freeSeats);
    }


}