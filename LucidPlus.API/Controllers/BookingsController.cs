using System.Security.Claims;
using LucidPlus.API.DTOs.Bookings;
using LucidPlus.API.Models;
using LucidPlus.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LucidPlus.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookings;

    public BookingsController(IBookingService bookings)
    {
        _bookings = bookings;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Renter creates a new booking request.</summary>
    [HttpPost, Authorize(Roles = "Renter")]
    public async Task<IActionResult> Create([FromBody] BookingCreateRequest request)
    {
        try
        {
            var booking = await _bookings.CreateAsync(CurrentUserId, request);
            return CreatedAtAction(nameof(GetMyBookings), booking);
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Renter views their own bookings.</summary>
    [HttpGet("my"), Authorize(Roles = "Renter")]
    public async Task<IActionResult> GetMyBookings()
    {
        var result = await _bookings.GetMyBookingsAsync(CurrentUserId);
        return Ok(result);
    }

    /// <summary>Owner views all incoming booking requests for their properties.</summary>
    [HttpGet("incoming"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> GetIncoming()
    {
        var result = await _bookings.GetIncomingBookingsAsync(CurrentUserId);
        return Ok(result);
    }

    /// <summary>Owner approves a booking request.</summary>
    [HttpPut("{id:guid}/approve"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> Approve(Guid id)
    {
        try
        {
            var result = await _bookings.UpdateStatusAsync(id, CurrentUserId, BookingStatus.Confirmed);
            return Ok(result);
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Owner rejects a booking request.</summary>
    [HttpPut("{id:guid}/reject"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> Reject(Guid id)
    {
        try
        {
            var result = await _bookings.UpdateStatusAsync(id, CurrentUserId, BookingStatus.Rejected);
            return Ok(result);
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
