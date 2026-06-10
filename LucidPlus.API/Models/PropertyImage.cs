using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LucidPlus.API.Models;

public class PropertyImage
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PropertyId { get; set; }

    [Required]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsPrimary { get; set; } = false;

    [ForeignKey("PropertyId")]
    public Property Property { get; set; } = null!;
}

public class Amenity
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PropertyId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [ForeignKey("PropertyId")]
    public Property Property { get; set; } = null!;
}
