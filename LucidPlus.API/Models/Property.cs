using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LucidPlus.API.Models;

public enum PropertyType { Apartment, House, Studio, Villa, Condo }

public class Property
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OwnerId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal RentPerMonth { get; set; }

    public PropertyType PropertyType { get; set; } = PropertyType.Apartment;

    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }

    public DateTime AvailableFrom { get; set; }

    public bool IsApproved { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    [ForeignKey("OwnerId")]
    public User Owner { get; set; } = null!;
    public ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();
    public ICollection<Amenity> Amenities { get; set; } = new List<Amenity>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
