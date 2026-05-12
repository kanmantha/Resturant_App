// MenuService - Domain models for menu items and categories
// Manages the restaurant's food offerings with pricing and availability

namespace MenuService.Models;

/// <summary>
/// Represents a single item on the restaurant's menu
/// </summary>
public class MenuItem
{
    public int Id { get; set; }

    /// <summary>Display name of the item (e.g. "Margherita Pizza")</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Detailed description of ingredients and preparation</summary>
    public string? Description { get; set; }

    /// <summary>Category grouping (e.g. "Pizzas", "Sides", "Beverages")</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Current price of the item</summary>
    public decimal Price { get; set; }

    /// <summary>URL to an image showing the menu item</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Whether the item is currently available for ordering</summary>
    public bool IsAvailable { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// A grouping category for menu items (e.g. Starters, Main Course, Desserts)
/// </summary>
public class Category
{
    public int Id { get; set; }

    /// <summary>Display name of the category</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Optional description of the category</summary>
    public string? Description { get; set; }

    /// <summary>Sort order for displaying categories</summary>
    public int DisplayOrder { get; set; }
}
