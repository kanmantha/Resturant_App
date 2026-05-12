// ReservationService - Domain model for table reservations
// Each reservation stores customer info, date/time, guest count, and status

namespace ReservationService.Models;

/// <summary>
/// Represents a table reservation at the restaurant
/// </summary>
public class Reservation
{
    public int Id { get; set; }

    /// <summary>Customer's full name</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Contact phone number</summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>Email address for confirmation</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Date of the reservation</summary>
    public DateTime ReservationDate { get; set; }

    /// <summary>Time slot string like "18:00" or "19:30"</summary>
    public string TimeSlot { get; set; } = string.Empty;

    /// <summary>Number of guests expected</summary>
    public int NumberOfGuests { get; set; }

    /// <summary>Assigned table number (set by staff)</summary>
    public int? TableNumber { get; set; }

    /// <summary>Reservation status: Confirmed, Cancelled, Completed, NoShow</summary>
    public string Status { get; set; } = "Confirmed";

    /// <summary>Special requests or notes</summary>
    public string? Notes { get; set; }

    /// <summary>Timestamp when the reservation was created</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Timestamp when the reservation was last updated</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
