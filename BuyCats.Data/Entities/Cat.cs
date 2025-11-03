using System.ComponentModel.DataAnnotations;

namespace BuyCats.Data.Entities;

public class Cat
{
    public int Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Breed { get; set; } = string.Empty;
    
    public int Age { get; set; }
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }
    
    public bool IsAvailable { get; set; } = true;
    
    [MaxLength(255)]
    public string? ImageUrl { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
}