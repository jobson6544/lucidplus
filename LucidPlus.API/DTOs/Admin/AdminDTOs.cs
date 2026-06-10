namespace LucidPlus.API.DTOs.Admin;

public class UserAdminDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int PropertyCount { get; set; }
    public int BookingCount { get; set; }
}

public class AdminListingDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal RentPerMonth { get; set; }
    public string PropertyType { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class MetricsDto
{
    public int TotalUsers { get; set; }
    public int TotalOwners { get; set; }
    public int TotalRenters { get; set; }
    public int ActiveListings { get; set; }
    public int PendingApprovals { get; set; }
    public int TotalBookings { get; set; }
    public int PendingBookings { get; set; }
    public int ConfirmedBookings { get; set; }
    public int RejectedBookings { get; set; }
    public decimal TotalRevenuePotential { get; set; }
}
