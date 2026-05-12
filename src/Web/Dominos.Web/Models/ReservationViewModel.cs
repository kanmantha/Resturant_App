// Dominos.Web - View models for the MVC web application
// These models are used to pass data between controllers and views

namespace Dominos.Web.Models;

/// <summary>
/// View model for displaying and creating reservations
/// Maps to the ReservationService API response
/// </summary>
public class ReservationViewModel
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; }
    public string TimeSlot { get; set; } = string.Empty;
    public int NumberOfGuests { get; set; }
    public int? TableNumber { get; set; }
    public string Status { get; set; } = "Confirmed";
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// View model for displaying menu items from the MenuService API
/// </summary>
public class MenuItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; }
}

/// <summary>
/// View model for dine-in orders from the OrderService API
/// </summary>
public class OrderViewModel
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int? ReservationId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = "Placed";
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<OrderItemViewModel> Items { get; set; } = new();
}

/// <summary>
/// A single line item within a dine-in order
/// </summary>
public class OrderItemViewModel
{
    public int Id { get; set; }
    public int MenuItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// View model for takeout orders from the TakeoutService API
/// </summary>
public class TakeoutViewModel
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public DateTime PickupTime { get; set; }
    public string Status { get; set; } = "Placed";
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<TakeoutItemViewModel> Items { get; set; } = new();
}

/// <summary>
/// A single line item within a takeout order
/// </summary>
public class TakeoutItemViewModel
{
    public int Id { get; set; }
    public int MenuItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// Wrapper for paginated API responses
/// </summary>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
