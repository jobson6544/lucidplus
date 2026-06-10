using LucidPlus.API.Data;
using LucidPlus.API.DTOs.Properties;
using LucidPlus.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LucidPlus.API.Services;

public interface IPropertyService
{
    Task<PagedResult<PropertyResponse>> GetAllAsync(PropertyFilterRequest filter);
    Task<PropertyResponse?> GetByIdAsync(Guid id);
    Task<List<PropertyResponse>> GetByOwnerAsync(Guid ownerId);
    Task<PropertyResponse> CreateAsync(Guid ownerId, PropertyCreateRequest request);
    Task<PropertyResponse> UpdateAsync(Guid id, Guid ownerId, PropertyUpdateRequest request);
    Task DeleteAsync(Guid id, Guid ownerId);
    Task<string> UploadImageAsync(Guid propertyId, Guid ownerId, IFormFile file);
}

public class PropertyService : IPropertyService
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public PropertyService(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<PagedResult<PropertyResponse>> GetAllAsync(PropertyFilterRequest filter)
    {
        var query = _db.Properties
            .Include(p => p.Owner)
            .Include(p => p.Images)
            .Include(p => p.Amenities)
            .Where(p => p.IsActive && p.IsApproved)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Location))
        {
            var loc = filter.Location.ToLower();
            query = query.Where(p => p.Address.ToLower().Contains(loc) || p.Title.ToLower().Contains(loc));
        }
        if (filter.MinPrice.HasValue) query = query.Where(p => p.RentPerMonth >= filter.MinPrice);
        if (filter.MaxPrice.HasValue) query = query.Where(p => p.RentPerMonth <= filter.MaxPrice);
        if (!string.IsNullOrWhiteSpace(filter.PropertyType) &&
            Enum.TryParse<PropertyType>(filter.PropertyType, true, out var pt))
            query = query.Where(p => p.PropertyType == pt);
        if (filter.MinBedrooms.HasValue) query = query.Where(p => p.Bedrooms >= filter.MinBedrooms);
        if (filter.MinBathrooms.HasValue) query = query.Where(p => p.Bathrooms >= filter.MinBathrooms);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<PropertyResponse>
        {
            Items = items.Select(MapToResponse).ToList(),
            TotalCount = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<PropertyResponse?> GetByIdAsync(Guid id)
    {
        var prop = await _db.Properties
            .Include(p => p.Owner)
            .Include(p => p.Images)
            .Include(p => p.Amenities)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

        return prop == null ? null : MapToResponse(prop);
    }

    public async Task<List<PropertyResponse>> GetByOwnerAsync(Guid ownerId)
    {
        var props = await _db.Properties
            .Include(p => p.Owner)
            .Include(p => p.Images)
            .Include(p => p.Amenities)
            .Where(p => p.OwnerId == ownerId && p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return props.Select(MapToResponse).ToList();
    }

    public async Task<PropertyResponse> CreateAsync(Guid ownerId, PropertyCreateRequest request)
    {
        if (!Enum.TryParse<PropertyType>(request.PropertyType, true, out var propType))
            propType = PropertyType.Apartment;

        var prop = new Property
        {
            OwnerId = ownerId,
            Title = request.Title,
            Description = request.Description,
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            RentPerMonth = request.RentPerMonth,
            PropertyType = propType,
            Bedrooms = request.Bedrooms,
            Bathrooms = request.Bathrooms,
            AvailableFrom = request.AvailableFrom,
            IsApproved = false, // Requires admin approval
            IsActive = true
        };

        _db.Properties.Add(prop);

        if (request.Amenities.Any())
        {
            _db.Amenities.AddRange(request.Amenities
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Select(a => new Amenity { PropertyId = prop.Id, Name = a.Trim() }));
        }

        await _db.SaveChangesAsync();

        // Reload with includes
        return (await GetByIdIncludingUnapproved(prop.Id))!;
    }

    public async Task<PropertyResponse> UpdateAsync(Guid id, Guid ownerId, PropertyUpdateRequest request)
    {
        var prop = await _db.Properties
            .Include(p => p.Amenities)
            .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId)
            ?? throw new KeyNotFoundException("Property not found or access denied.");

        if (!Enum.TryParse<PropertyType>(request.PropertyType, true, out var propType))
            propType = PropertyType.Apartment;

        prop.Title = request.Title;
        prop.Description = request.Description;
        prop.Address = request.Address;
        prop.Latitude = request.Latitude;
        prop.Longitude = request.Longitude;
        prop.RentPerMonth = request.RentPerMonth;
        prop.PropertyType = propType;
        prop.Bedrooms = request.Bedrooms;
        prop.Bathrooms = request.Bathrooms;
        prop.AvailableFrom = request.AvailableFrom;

        // Replace amenities
        _db.Amenities.RemoveRange(prop.Amenities);
        _db.Amenities.AddRange(request.Amenities
            .Where(a => !string.IsNullOrWhiteSpace(a))
            .Select(a => new Amenity { PropertyId = prop.Id, Name = a.Trim() }));

        await _db.SaveChangesAsync();
        return (await GetByIdIncludingUnapproved(id))!;
    }

    public async Task DeleteAsync(Guid id, Guid ownerId)
    {
        var prop = await _db.Properties
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId && p.IsActive)
            ?? throw new KeyNotFoundException("Property not found or access denied.");

        // Delete physical image files from disk
        var uploadsDir = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
        foreach (var img in prop.Images.Where(i => i.ImageUrl.StartsWith("/uploads/")))
        {
            var filePath = Path.Combine(uploadsDir, img.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(filePath)) File.Delete(filePath);
        }

        // Hard delete — EF cascade removes Images, Amenities, Bookings
        _db.Properties.Remove(prop);
        await _db.SaveChangesAsync();
    }

    public async Task<string> UploadImageAsync(Guid propertyId, Guid ownerId, IFormFile file)
    {
        var prop = await _db.Properties.FirstOrDefaultAsync(p => p.Id == propertyId && p.OwnerId == ownerId)
            ?? throw new KeyNotFoundException("Property not found or access denied.");

        var uploadsDir = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
        Directory.CreateDirectory(uploadsDir);

        var ext = Path.GetExtension(file.FileName).ToLower();
        if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(ext))
            throw new InvalidOperationException("Invalid file type. Only JPG, PNG, WEBP allowed.");

        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadsDir, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        var hasPrimary = await _db.PropertyImages.AnyAsync(i => i.PropertyId == propertyId && i.IsPrimary);
        var image = new PropertyImage
        {
            PropertyId = propertyId,
            ImageUrl = $"/uploads/{fileName}",
            IsPrimary = !hasPrimary
        };

        _db.PropertyImages.Add(image);
        await _db.SaveChangesAsync();

        return image.ImageUrl;
    }

    private async Task<PropertyResponse?> GetByIdIncludingUnapproved(Guid id)
    {
        var prop = await _db.Properties
            .Include(p => p.Owner)
            .Include(p => p.Images)
            .Include(p => p.Amenities)
            .FirstOrDefaultAsync(p => p.Id == id);
        return prop == null ? null : MapToResponse(prop);
    }

    private static PropertyResponse MapToResponse(Property p) => new()
    {
        Id = p.Id,
        OwnerId = p.OwnerId,
        OwnerName = p.Owner?.FullName ?? string.Empty,
        Title = p.Title,
        Description = p.Description,
        Address = p.Address,
        Latitude = p.Latitude,
        Longitude = p.Longitude,
        RentPerMonth = p.RentPerMonth,
        PropertyType = p.PropertyType.ToString(),
        Bedrooms = p.Bedrooms,
        Bathrooms = p.Bathrooms,
        AvailableFrom = p.AvailableFrom,
        IsApproved = p.IsApproved,
        IsActive = p.IsActive,
        CreatedAt = p.CreatedAt,
        Amenities = p.Amenities.Select(a => a.Name).ToList(),
        Images = p.Images.Select(i => new PropertyImageDto
        {
            Id = i.Id,
            ImageUrl = i.ImageUrl,
            IsPrimary = i.IsPrimary
        }).ToList(),
        PrimaryImage = p.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl
                       ?? p.Images.FirstOrDefault()?.ImageUrl
    };
}
