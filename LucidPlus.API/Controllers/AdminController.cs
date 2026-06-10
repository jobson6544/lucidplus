using LucidPlus.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LucidPlus.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _admin;

    public AdminController(IAdminService admin)
    {
        _admin = admin;
    }

    /// <summary>Get all users (admin view).</summary>
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        return Ok(await _admin.GetAllUsersAsync());
    }

    /// <summary>Toggle a user's active status (activate/deactivate).</summary>
    [HttpPut("users/{id:guid}/toggle")]
    public async Task<IActionResult> ToggleUser(Guid id)
    {
        try
        {
            await _admin.ToggleUserActiveAsync(id);
            return Ok(new { message = "User status updated." });
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Get all property listings (admin view).</summary>
    [HttpGet("listings")]
    public async Task<IActionResult> GetListings()
    {
        return Ok(await _admin.GetAllListingsAsync());
    }

    /// <summary>Approve a property listing.</summary>
    [HttpPut("listings/{id:guid}/approve")]
    public async Task<IActionResult> ApproveListing(Guid id)
    {
        try
        {
            await _admin.ApproveListing(id);
            return Ok(new { message = "Listing approved." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>Toggle a listing's active status.</summary>
    [HttpPut("listings/{id:guid}/toggle")]
    public async Task<IActionResult> ToggleListing(Guid id)
    {
        try
        {
            await _admin.ToggleListingActiveAsync(id);
            return Ok(new { message = "Listing status updated." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>Get platform metrics for the admin dashboard.</summary>
    [HttpGet("metrics")]
    public async Task<IActionResult> GetMetrics()
    {
        return Ok(await _admin.GetMetricsAsync());
    }
}
