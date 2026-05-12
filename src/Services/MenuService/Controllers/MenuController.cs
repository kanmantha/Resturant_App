// MenuService - REST API controller for browsing menu items and categories
// Supports filtering by category and checking availability

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MenuService.Data;
using MenuService.Models;

namespace MenuService.Controllers;

/// <summary>
/// API endpoints for the restaurant menu catalog
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    private readonly MenuDbContext _context;

    public MenuController(MenuDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /api/menu?category=Pizzas&search=Marg - Returns menu items, optionally filtered
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MenuItem>>> GetAll(
        [FromQuery] string? category,
        [FromQuery] string? search)
    {
        var query = _context.MenuItems.AsQueryable();
        if (!string.IsNullOrEmpty(category))
            query = query.Where(m => m.Category == category);
        if (!string.IsNullOrEmpty(search))
            query = query.Where(m => m.Name.Contains(search) || (m.Description != null && m.Description.Contains(search)));
        return await query.OrderBy(m => m.Category).ThenBy(m => m.Name).ToListAsync();
    }

    /// <summary>GET /api/menu/{id} - Returns a specific menu item</summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MenuItem>> GetById(int id)
    {
        var item = await _context.MenuItems.FindAsync(id);
        if (item == null) return NotFound();
        return item;
    }

    /// <summary>POST /api/menu - Adds a new item to the menu (admin)</summary>
    [HttpPost]
    public async Task<ActionResult<MenuItem>> Create(MenuItem item)
    {
        item.CreatedAt = DateTime.UtcNow;
        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    /// <summary>PUT /api/menu/{id} - Updates a menu item (admin)</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, MenuItem item)
    {
        if (id != item.Id) return BadRequest();
        _context.Entry(item).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>DELETE /api/menu/{id} - Removes a menu item (admin)</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.MenuItems.FindAsync(id);
        if (item == null) return NotFound();
        _context.MenuItems.Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>GET /api/menu/categories - Returns all food categories</summary>
    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
    {
        return await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
    }
}
