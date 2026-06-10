using LucidPlus.API.Data;
using LucidPlus.API.DTOs.Bookings;
using LucidPlus.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LucidPlus.API.Services;

public interface IBookingService
{
    Task<BookingResponse> CreateAsync(Guid renterId, BookingCreateRequest request);
    Task<List<BookingResponse>> GetMyBookingsAsync(Guid renterId);
    Task<List<BookingResponse>> GetIncomingBookingsAsync(Guid ownerId);
    Task<BookingResponse> UpdateStatusAsync(Guid bookingId, Guid ownerId, BookingStatus status);
}

public class BookingService : IBookingService
{
    private readonly AppDbContext _db;

    public BookingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<BookingResponse> CreateAsync(Guid renterId, BookingCreateRequest request)
    {
        var property = await _db.Properties
            .FirstOrDefaultAsync(p => p.Id == request.PropertyId && p.IsActive && p.IsApproved)
            ?? throw new KeyNotFoundException("Property not found or not available.");

        // Check for existing pending booking by this renter
        var exists = await _db.Bookings.AnyAsync(b =>
            b.PropertyId == request.PropertyId &&
            b.RenterId == renterId &&
            b.Status == BookingStatus.Pending);

        if (exists) throw new InvalidOperationException("You already have a pending booking for this property.");

        var booking = new Booking
        {
            PropertyId = request.PropertyId,
            RenterId = renterId,
            MoveInDate = request.MoveInDate,
            DurationMonths = request.DurationMonths,
            Message = request.Message,
            Status = BookingStatus.Pending
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return await MapToResponse(booking.Id);
    }

    public async Task<List<BookingResponse>> GetMyBookingsAsync(Guid renterId)
    {
        var bookings = await _db.Bookings
            .Where(b => b.RenterId == renterId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => b.Id)
            .ToListAsync();

        var result = new List<BookingResponse>();
        foreach (var id in bookings) result.Add(await MapToResponse(id));
        return result;
    }

    public async Task<List<BookingResponse>> GetIncomingBookingsAsync(Guid ownerId)
    {
        var bookings = await _db.Bookings
            .Include(b => b.Property)
            .Where(b => b.Property.OwnerId == ownerId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => b.Id)
            .ToListAsync();

        var result = new List<BookingResponse>();
        foreach (var id in bookings) result.Add(await MapToResponse(id));
        return result;
    }

    public async Task<BookingResponse> UpdateStatusAsync(Guid bookingId, Guid ownerId, BookingStatus status)
    {
        var booking = await _db.Bookings
            .Include(b => b.Property)
            .FirstOrDefaultAsync(b => b.Id == bookingId && b.Property.OwnerId == ownerId)
            ?? throw new KeyNotFoundException("Booking not found or access denied.");

        if (booking.Status != BookingStatus.Pending)
            throw new InvalidOperationException("Only pending bookings can be updated.");

        booking.Status = status;
        await _db.SaveChangesAsync();

        return await MapToResponse(bookingId);
    }

    private async Task<BookingResponse> MapToResponse(Guid bookingId)
    {
        var b = await _db.Bookings
            .Include(b => b.Property).ThenInclude(p => p.Images)
            .Include(b => b.Renter)
            .FirstAsync(b => b.Id == bookingId);

        return new BookingResponse
        {
            Id = b.Id,
            PropertyId = b.PropertyId,
            PropertyTitle = b.Property.Title,
            PropertyAddress = b.Property.Address,
            PropertyImage = b.Property.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl
                           ?? b.Property.Images.FirstOrDefault()?.ImageUrl,
            RentPerMonth = b.Property.RentPerMonth,
            RenterId = b.RenterId,
            RenterName = b.Renter.FullName,
            RenterEmail = b.Renter.Email,
            MoveInDate = b.MoveInDate,
            DurationMonths = b.DurationMonths,
            Status = b.Status.ToString(),
            Message = b.Message,
            CreatedAt = b.CreatedAt
        };
    }
}
