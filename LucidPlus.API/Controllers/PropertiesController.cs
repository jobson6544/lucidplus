using System.Security.Claims;
using LucidPlus.API.Data;
using LucidPlus.API.DTOs.Properties;
using LucidPlus.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LucidPlus.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly IPropertyService _properties;
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public PropertiesController(IPropertyService properties, AppDbContext db, IWebHostEnvironment env)
    {
        _properties = properties;
        _db = db;
        _env = env;
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>Browse all approved properties with optional filters.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PropertyFilterRequest filter)
    {
        var result = await _properties.GetAllAsync(filter);
        return Ok(result);
    }

    /// <summary>Get a single property by ID.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var prop = await _properties.GetByIdAsync(id);
        return prop == null ? NotFound(new { message = "Property not found." }) : Ok(prop);
    }

    /// <summary>Get all properties belonging to the authenticated owner.</summary>
    [HttpGet("my"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> GetMyProperties()
    {
        var props = await _properties.GetByOwnerAsync(CurrentUserId);
        return Ok(props);
    }

    /// <summary>Create a new property listing.</summary>
    [HttpPost, Authorize(Roles = "Owner")]
    public async Task<IActionResult> Create([FromBody] PropertyCreateRequest request)
    {
        try
        {
            var prop = await _properties.CreateAsync(CurrentUserId, request);
            return CreatedAtAction(nameof(GetById), new { id = prop.Id }, prop);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Update an existing property (owner only).</summary>
    [HttpPut("{id:guid}"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PropertyUpdateRequest request)
    {
        try
        {
            var prop = await _properties.UpdateAsync(id, CurrentUserId, request);
            return Ok(prop);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>Soft-delete a property (owner only).</summary>
    [HttpDelete("{id:guid}"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _properties.DeleteAsync(id, CurrentUserId);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>Upload an image to a property (owner only).</summary>
    [HttpPost("{id:guid}/images"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> UploadImage(Guid id, IFormFile file)
    {
        try
        {
            var url = await _properties.UploadImageAsync(id, CurrentUserId, file);
            return Ok(new { imageUrl = url });
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Delete a specific image from a property (owner only).</summary>
    [HttpDelete("{id:guid}/images/{imageId:guid}"), Authorize(Roles = "Owner")]
    public async Task<IActionResult> DeleteImage(Guid id, Guid imageId)
    {
        var property = await _db.Properties
            .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == CurrentUserId);
        if (property == null)
            return NotFound(new { message = "Property not found or access denied." });

        var image = await _db.PropertyImages
            .FirstOrDefaultAsync(img => img.Id == imageId && img.PropertyId == id);
        if (image == null)
            return NotFound(new { message = "Image not found." });

        // Delete the physical file if it's a local upload
        if (image.ImageUrl.StartsWith("/uploads/"))
        {
            var filePath = Path.Combine(_env.WebRootPath ?? "wwwroot",
                image.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }

        // If deleted image was primary, promote the next one
        if (image.IsPrimary)
        {
            var nextImage = await _db.PropertyImages
                .Where(img => img.PropertyId == id && img.Id != imageId)
                .FirstOrDefaultAsync();
            if (nextImage != null) nextImage.IsPrimary = true;
        }

        _db.PropertyImages.Remove(image);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
