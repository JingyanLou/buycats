using System.ComponentModel.DataAnnotations;

namespace BuyCats.Api.DTOs;

public class CatDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Breed { get; set; } = string.Empty;
    public int Age { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateCatDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Breed { get; set; } = string.Empty;
    
    [Range(0, 30)]
    public int Age { get; set; }
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }
    
    [MaxLength(255)]
    public string? ImageUrl { get; set; }
}

public class UpdateCatDto
{
    [MaxLength(100)]
    public string? Name { get; set; }
    
    [MaxLength(50)]
    public string? Breed { get; set; }
    
    [Range(0, 30)]
    public int? Age { get; set; }
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal? Price { get; set; }
    
    public bool? IsAvailable { get; set; }
    
    [MaxLength(255)]
    public string? ImageUrl { get; set; }
}