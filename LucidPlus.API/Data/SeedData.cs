using LucidPlus.API.Data;
using LucidPlus.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LucidPlus.API.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();

        // Seed admin if not present
        if (!await context.Users.AnyAsync(u => u.Role == UserRole.Admin))
        {
            var admin = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Admin User",
                Email = "admin@lucidplus.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = UserRole.Admin,
                IsActive = true
            };
            context.Users.Add(admin);
        }

        // Seed demo owner
        User? owner = null;
        if (!await context.Users.AnyAsync(u => u.Role == UserRole.Owner))
        {
            owner = new User
            {
                Id = Guid.NewGuid(),
                FullName = "John Smith",
                Email = "owner@lucidplus.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Owner@123"),
                Role = UserRole.Owner,
                IsActive = true
            };
            context.Users.Add(owner);
        }
        else
        {
            owner = await context.Users.FirstAsync(u => u.Role == UserRole.Owner);
        }

        // Seed demo renter
        if (!await context.Users.AnyAsync(u => u.Role == UserRole.Renter))
        {
            var renter = new User
            {
                Id = Guid.NewGuid(),
                FullName = "Jane Doe",
                Email = "renter@lucidplus.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Renter@123"),
                Role = UserRole.Renter,
                IsActive = true
            };
            context.Users.Add(renter);
        }

        // Seed sample properties
        if (!await context.Properties.AnyAsync())
        {
            var properties = new List<Property>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    OwnerId = owner.Id,
                    Title = "Modern Downtown Apartment",
                    Description = "A stunning modern apartment in the heart of the city with floor-to-ceiling windows and premium finishes. Walking distance to restaurants, cafes, and public transit.",
                    Address = "123 Main Street, Downtown, New York, NY 10001",
                    Latitude = 40.7128, Longitude = -74.0060,
                    RentPerMonth = 3500,
                    PropertyType = PropertyType.Apartment,
                    Bedrooms = 2, Bathrooms = 2,
                    AvailableFrom = DateTime.UtcNow.AddDays(7),
                    IsApproved = true, IsActive = true
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    OwnerId = owner.Id,
                    Title = "Cozy Studio Near University",
                    Description = "Perfect studio for students or young professionals. Fully furnished with high-speed WiFi, just 5 minutes from the university campus.",
                    Address = "456 College Ave, Midtown, New York, NY 10025",
                    Latitude = 40.7282, Longitude = -73.9942,
                    RentPerMonth = 1800,
                    PropertyType = PropertyType.Studio,
                    Bedrooms = 0, Bathrooms = 1,
                    AvailableFrom = DateTime.UtcNow.AddDays(3),
                    IsApproved = true, IsActive = true
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    OwnerId = owner.Id,
                    Title = "Spacious Family House with Garden",
                    Description = "A beautiful 4-bedroom house with a large backyard garden, perfect for families. Quiet neighborhood with excellent schools nearby.",
                    Address = "789 Oak Lane, Brooklyn, New York, NY 11201",
                    Latitude = 40.6892, Longitude = -73.9442,
                    RentPerMonth = 4800,
                    PropertyType = PropertyType.House,
                    Bedrooms = 4, Bathrooms = 3,
                    AvailableFrom = DateTime.UtcNow.AddDays(14),
                    IsApproved = true, IsActive = true
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    OwnerId = owner.Id,
                    Title = "Luxury Penthouse with City Views",
                    Description = "Experience ultimate luxury in this stunning penthouse apartment with panoramic city views, private rooftop terrace, and concierge service.",
                    Address = "1000 Sky Tower, Upper East Side, New York, NY 10065",
                    Latitude = 40.7731, Longitude = -73.9565,
                    RentPerMonth = 8500,
                    PropertyType = PropertyType.Villa,
                    Bedrooms = 3, Bathrooms = 3,
                    AvailableFrom = DateTime.UtcNow.AddDays(30),
                    IsApproved = true, IsActive = true
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    OwnerId = owner.Id,
                    Title = "Charming Brooklyn Condo",
                    Description = "A charming 2-bedroom condo in vibrant Brooklyn. Features exposed brick walls, hardwood floors, and a private balcony overlooking tree-lined streets.",
                    Address = "321 Bedford Ave, Williamsburg, Brooklyn, NY 11211",
                    Latitude = 40.7144, Longitude = -73.9614,
                    RentPerMonth = 3200,
                    PropertyType = PropertyType.Condo,
                    Bedrooms = 2, Bathrooms = 1,
                    AvailableFrom = DateTime.UtcNow.AddDays(10),
                    IsApproved = true, IsActive = true
                }
            };

            context.Properties.AddRange(properties);
            await context.SaveChangesAsync();

            // Seed amenities
            var amenityData = new (Guid propId, string[] amenities)[]
            {
                (properties[0].Id, new[] { "WiFi", "Air Conditioning", "Gym", "Doorman", "Elevator", "Dishwasher" }),
                (properties[1].Id, new[] { "WiFi", "Laundry", "Air Conditioning", "Furnished" }),
                (properties[2].Id, new[] { "WiFi", "Parking", "Garden", "Pet Friendly", "Washer/Dryer", "Storage" }),
                (properties[3].Id, new[] { "WiFi", "Pool", "Gym", "Concierge", "Parking", "Air Conditioning", "Rooftop Terrace" }),
                (properties[4].Id, new[] { "WiFi", "Air Conditioning", "Balcony", "Dishwasher", "Elevator" })
            };

            foreach (var (propId, amenityNames) in amenityData)
            {
                context.Amenities.AddRange(amenityNames.Select(name => new Amenity
                {
                    PropertyId = propId,
                    Name = name
                }));
            }

            // Seed sample images (using Unsplash placeholder URLs)
            var imageData = new (Guid propId, string[] urls, bool[] primaries)[]
            {
                (properties[0].Id,
                    new[] { "/uploads/apt1-main.jpg", "/uploads/apt1-2.jpg", "/uploads/apt1-3.jpg" },
                    new[] { true, false, false }),
                (properties[1].Id,
                    new[] { "/uploads/studio1-main.jpg", "/uploads/studio1-2.jpg" },
                    new[] { true, false }),
                (properties[2].Id,
                    new[] { "/uploads/house1-main.jpg", "/uploads/house1-2.jpg", "/uploads/house1-3.jpg" },
                    new[] { true, false, false }),
                (properties[3].Id,
                    new[] { "/uploads/penthouse1-main.jpg", "/uploads/penthouse1-2.jpg" },
                    new[] { true, false }),
                (properties[4].Id,
                    new[] { "/uploads/condo1-main.jpg", "/uploads/condo1-2.jpg" },
                    new[] { true, false })
            };

            foreach (var (propId, urls, primaries) in imageData)
            {
                for (int i = 0; i < urls.Length; i++)
                {
                    context.PropertyImages.Add(new PropertyImage
                    {
                        PropertyId = propId,
                        ImageUrl = urls[i],
                        IsPrimary = primaries[i]
                    });
                }
            }
        }

        await context.SaveChangesAsync();
    }
}
