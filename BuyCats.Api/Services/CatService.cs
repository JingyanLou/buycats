using BuyCats.Api.DTOs;
using BuyCats.Data.Data;
using BuyCats.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BuyCats.Api.Services;

public class CatService : ICatService
{
    private readonly BuyCatsDbContext _context;

    public CatService(BuyCatsDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CatDto>> GetAllCatsAsync()
    {
        var cats = await _context.Cats
            .OrderBy(c => c.Name)
            .ToListAsync();

        return cats.Select(MapToDto);
    }

    public async Task<CatDto?> GetCatByIdAsync(int id)
    {
        var cat = await _context.Cats
            .FirstOrDefaultAsync(c => c.Id == id);

        return cat == null ? null : MapToDto(cat);
    }

    public async Task<CatDto> CreateCatAsync(CreateCatDto createCatDto)
    {
        var cat = new Cat
        {
            Name = createCatDto.Name,
            Breed = createCatDto.Breed,
            Age = createCatDto.Age,
            Description = createCatDto.Description,
            Price = createCatDto.Price,
            ImageUrl = createCatDto.ImageUrl,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Cats.Add(cat);
        await _context.SaveChangesAsync();

        return MapToDto(cat);
    }

    public async Task<CatDto?> UpdateCatAsync(int id, UpdateCatDto updateCatDto)
    {
        var cat = await _context.Cats.FindAsync(id);
        if (cat == null) return null;

        if (!string.IsNullOrEmpty(updateCatDto.Name))
            cat.Name = updateCatDto.Name;
        
        if (!string.IsNullOrEmpty(updateCatDto.Breed))
            cat.Breed = updateCatDto.Breed;
        
        if (updateCatDto.Age.HasValue)
            cat.Age = updateCatDto.Age.Value;
        
        if (updateCatDto.Description != null)
            cat.Description = updateCatDto.Description;
        
        if (updateCatDto.Price.HasValue)
            cat.Price = updateCatDto.Price.Value;
        
        if (updateCatDto.IsAvailable.HasValue)
            cat.IsAvailable = updateCatDto.IsAvailable.Value;
        
        if (updateCatDto.ImageUrl != null)
            cat.ImageUrl = updateCatDto.ImageUrl;

        cat.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(cat);
    }

    public async Task<bool> DeleteCatAsync(int id)
    {
        var cat = await _context.Cats.FindAsync(id);
        if (cat == null) return false;

        _context.Cats.Remove(cat);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<CatDto>> GetAvailableCatsAsync()
    {
        var cats = await _context.Cats
            .Where(c => c.IsAvailable)
            .OrderBy(c => c.Name)
            .ToListAsync();

        return cats.Select(MapToDto);
    }

    public async Task<IEnumerable<CatDto>> GetCatsByBreedAsync(string breed)
    {
        var cats = await _context.Cats
            .Where(c => c.Breed.ToLower().Contains(breed.ToLower()))
            .OrderBy(c => c.Name)
            .ToListAsync();

        return cats.Select(MapToDto);
    }

    private static CatDto MapToDto(Cat cat)
    {
        return new CatDto
        {
            Id = cat.Id,
            Name = cat.Name,
            Breed = cat.Breed,
            Age = cat.Age,
            Description = cat.Description,
            Price = cat.Price,
            IsAvailable = cat.IsAvailable,
            ImageUrl = cat.ImageUrl,
            CreatedAt = cat.CreatedAt,
            UpdatedAt = cat.UpdatedAt
        };
    }
}