// ReservationService - REST API controller for managing table reservations
// Provides CRUD endpoints for the reservation lifecycle

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReservationService.Data;
using ReservationService.Models;

namespace ReservationService.Controllers;

/// <summary>
/// API endpoints for creating, reading, updating, and deleting reservations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly ReservationDbContext _context;

    public ReservationsController(ReservationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /api/reservations - Returns reservations with optional search and pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Reservation>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = _context.Reservations.AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(r => r.CustomerName.Contains(search) || r.Phone.Contains(search));

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        Response.Headers["X-Total-Count"] = total.ToString();
        Response.Headers["X-Page"] = page.ToString();
        Response.Headers["X-Page-Size"] = pageSize.ToString();

        return Ok(items);
    }

    /// <summary>GET /api/reservations/{id} - Returns a specific reservation</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Reservation>> GetById(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation == null) return NotFound();
        return reservation;
    }

    /// <summary>POST /api/reservations - Creates a new reservation</summary>
    [HttpPost]
    public async Task<ActionResult<Reservation>> Create(Reservation reservation)
    {
        // Set timestamps and add to database
        reservation.CreatedAt = DateTime.UtcNow;
        reservation.UpdatedAt = DateTime.UtcNow;
        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    /// <summary>PUT /api/reservations/{id} - Updates an existing reservation</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Reservation reservation)
    {
        if (id != reservation.Id) return BadRequest();
        reservation.UpdatedAt = DateTime.UtcNow;
        _context.Entry(reservation).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>DELETE /api/reservations/{id} - Deletes a reservation</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation == null) return NotFound();
        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
