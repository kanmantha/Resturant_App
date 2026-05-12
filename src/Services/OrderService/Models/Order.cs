// OrderService - Domain models for dine-in orders
// An Order contains one or more OrderItems linked to menu items

using System.Text.Json.Serialization;

namespace OrderService.Models;

/// <summary>
/// Represents a dine-in food order placed at the restaurant
/// Can optionally be linked to a reservation
/// </summary>
public class Order
{
    public int Id { get; set; }

    /// <summary>Customer who placed the order</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Contact phone number</summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>Customer email</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Optional link to a reservation (if dining in)</summary>
    public int? ReservationId { get; set; }

    /// <summary>When the order was placed</summary>
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    /// <summary>Order status: Placed, Preparing, Ready, Delivered, Paid</summary>
    public string Status { get; set; } = "Placed";

    /// <summary>Total cost of all items in the order</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Special instructions for the kitchen</summary>
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Line items for this order</summary>
    public List<OrderItem> Items { get; set; } = new();
}

/// <summary>
/// A single line item within an order
/// </summary>
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }

    /// <summary>Reference to the menu item (from MenuService)</summary>
    public int MenuItemId { get; set; }

    /// <summary>Name of the item at time of ordering (denormalized for historical data)</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Quantity ordered</summary>
    public int Quantity { get; set; }

    /// <summary>Price per unit at time of ordering</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Special preparation notes for this item</summary>
    public string? Notes { get; set; }

    /// <summary>Navigation property to parent order</summary>
    [JsonIgnore]
    public Order Order { get; set; } = null!;
}
