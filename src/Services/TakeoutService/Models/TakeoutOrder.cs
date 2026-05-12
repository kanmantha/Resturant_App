// TakeoutService - Domain models for takeout orders
// Separate from dine-in orders to allow independent scaling and lifecycle

using System.Text.Json.Serialization;

namespace TakeoutService.Models;

/// <summary>
/// Represents a takeout order placed by a customer for pickup
/// </summary>
public class TakeoutOrder
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>When the order was placed online</summary>
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    /// <summary>When the customer plans to pick up the order</summary>
    public DateTime PickupTime { get; set; }

    /// <summary>Status: Placed, Preparing, Ready, PickedUp, Cancelled</summary>
    public string Status { get; set; } = "Placed";

    /// <summary>Total cost before any discounts</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Customer instructions for the order</summary>
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Line items for this takeout order</summary>
    public List<TakeoutOrderItem> Items { get; set; } = new();
}

/// <summary>
/// A single item in a takeout order
/// </summary>
public class TakeoutOrderItem
{
    public int Id { get; set; }
    public int TakeoutOrderId { get; set; }
    public int MenuItemId { get; set; }

    /// <summary>Item name at time of ordering (denormalized)</summary>
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Notes { get; set; }

    /// <summary>Navigation property to the parent order</summary>
    [JsonIgnore]
    public TakeoutOrder TakeoutOrder { get; set; } = null!;
}
