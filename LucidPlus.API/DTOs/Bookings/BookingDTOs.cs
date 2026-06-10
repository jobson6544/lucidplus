namespace LucidPlus.API.DTOs.Bookings;

public class BookingCreateRequest
{
    public Guid PropertyId { get; set; }
    public DateTime MoveInDate { get; set; }
    public int DurationMonths { get; set; }
    public string? Message { get; set; }
}

public class BookingResponse
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }
    public string PropertyTitle { get; set; } = string.Empty;
    public string PropertyAddress { get; set; } = string.Empty;
    public string? PropertyImage { get; set; }
    public decimal RentPerMonth { get; set; }
    public Guid RenterId { get; set; }
    public string RenterName { get; set; } = string.Empty;
    public string RenterEmail { get; set; } = string.Empty;
    public DateTime MoveInDate { get; set; }
    public int DurationMonths { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalAmount => RentPerMonth * DurationMonths;
}
