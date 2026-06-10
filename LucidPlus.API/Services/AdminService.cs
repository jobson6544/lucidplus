using LucidPlus.API.Data;
using LucidPlus.API.DTOs.Admin;
using LucidPlus.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LucidPlus.API.Services;

public interface IAdminService
{
    Task<List<UserAdminDto>> GetAllUsersAsync();
    Task ToggleUserActiveAsync(Guid userId);
    Task<List<AdminListingDto>> GetAllListingsAsync();
    Task ApproveListing(Guid propertyId);
    Task ToggleListingActiveAsync(Guid propertyId);
    Task<MetricsDto> GetMetricsAsync();
}

public class AdminService : IAdminService
{
    private readonly AppDbContext _db;

    public AdminService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<UserAdminDto>> GetAllUsersAsync()
    {
        var users = await _db.Users
            .Include(u => u.Properties)
            .Include(u => u.Bookings)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        return users.Select(u => new UserAdminDto
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            Role = u.Role.ToString(),
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt,
            PropertyCount = u.Properties.Count,
            BookingCount = u.Bookings.Count
        }).ToList();
    }

    public async Task ToggleUserActiveAsync(Guid userId)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");
        if (user.Role == UserRole.Admin)
            throw new InvalidOperationException("Cannot deactivate admin accounts.");
        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();
    }

    public async Task<List<AdminListingDto>> GetAllListingsAsync()
    {
        var props = await _db.Properties
            .Include(p => p.Owner)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return props.Select(p => new AdminListingDto
        {
            Id = p.Id,
            Title = p.Title,
            OwnerName = p.Owner?.FullName ?? "Unknown",
            Address = p.Address,
            RentPerMonth = p.RentPerMonth,
            PropertyType = p.PropertyType.ToString(),
            IsApproved = p.IsApproved,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt
        }).ToList();
    }

    public async Task ApproveListing(Guid propertyId)
    {
        var prop = await _db.Properties.FindAsync(propertyId)
            ?? throw new KeyNotFoundException("Property not found.");
        prop.IsApproved = true;
        await _db.SaveChangesAsync();
    }

    public async Task ToggleListingActiveAsync(Guid propertyId)
    {
        var prop = await _db.Properties.FindAsync(propertyId)
            ?? throw new KeyNotFoundException("Property not found.");
        prop.IsActive = !prop.IsActive;
        await _db.SaveChangesAsync();
    }

    public async Task<MetricsDto> GetMetricsAsync()
    {
        var totalUsers = await _db.Users.CountAsync(u => u.Role != UserRole.Admin);
        var totalOwners = await _db.Users.CountAsync(u => u.Role == UserRole.Owner);
        var totalRenters = await _db.Users.CountAsync(u => u.Role == UserRole.Renter);
        var activeListings = await _db.Properties.CountAsync(p => p.IsActive && p.IsApproved);
        var pendingApprovals = await _db.Properties.CountAsync(p => p.IsActive && !p.IsApproved);
        var totalBookings = await _db.Bookings.CountAsync();
        var pendingBookings = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Pending);
        var confirmedBookings = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Confirmed);
        var rejectedBookings = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Rejected);
        var revPotential = await _db.Properties
            .Where(p => p.IsActive && p.IsApproved)
            .SumAsync(p => p.RentPerMonth);

        return new MetricsDto
        {
            TotalUsers = totalUsers,
            TotalOwners = totalOwners,
            TotalRenters = totalRenters,
            ActiveListings = activeListings,
            PendingApprovals = pendingApprovals,
            TotalBookings = totalBookings,
            PendingBookings = pendingBookings,
            ConfirmedBookings = confirmedBookings,
            RejectedBookings = rejectedBookings,
            TotalRevenuePotential = revPotential
        };
    }
}
