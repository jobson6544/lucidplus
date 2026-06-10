using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LucidPlus.API.Models;

public enum BookingStatus { Pending, Confirmed, Rejected }

public class Booking
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PropertyId { get; set; }
    public Guid RenterId { get; set; }

    public DateTime MoveInDate { get; set; }
    public int DurationMonths { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    public string? Message { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    [ForeignKey("PropertyId")]
    public Property Property { get; set; } = null!;

    [ForeignKey("RenterId")]
    public User Renter { get; set; } = null!;
}
