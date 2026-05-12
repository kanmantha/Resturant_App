// TakeoutService - REST API controller for takeout orders
// Separate from dine-in orders for independent scaling

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TakeoutService.Data;
using TakeoutService.Models;

namespace TakeoutService.Controllers;

/// <summary>
/// API endpoints for managing takeout orders (online ordering for pickup)
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TakeoutOrdersController : ControllerBase
{
    private readonly TakeoutDbContext _context;

    public TakeoutOrdersController(TakeoutDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /api/takeoutorders - Returns takeout orders with optional search and pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TakeoutOrder>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = _context.TakeoutOrders.Include(o => o.Items).AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(o => o.CustomerName.Contains(search) || o.Phone.Contains(search));

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        Response.Headers["X-Total-Count"] = total.ToString();
        Response.Headers["X-Page"] = page.ToString();
        Response.Headers["X-Page-Size"] = pageSize.ToString();

        return Ok(items);
    }

    /// <summary>GET /api/takeoutorders/{id} - Returns a specific takeout order</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TakeoutOrder>> GetById(int id)
    {
        var order = await _context.TakeoutOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return order;
    }

    /// <summary>POST /api/takeoutorders - Creates a new takeout order</summary>
    [HttpPost]
    public async Task<ActionResult<TakeoutOrder>> Create([FromBody] TakeoutOrder order)
    {
        order.CreatedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;
        order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);
        _context.TakeoutOrders.Add(order);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    /// <summary>PUT /api/takeoutorders/{id}/status - Updates order status</summary>
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        var order = await _context.TakeoutOrders.FindAsync(id);
        if (order == null) return NotFound();
        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>DELETE /api/takeoutorders/{id} - Deletes a takeout order</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _context.TakeoutOrders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        _context.TakeoutOrders.Remove(order);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
