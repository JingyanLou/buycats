using BuyCats.Api.DTOs;

namespace BuyCats.Api.Services;

public interface ICatService
{
    Task<IEnumerable<CatDto>> GetAllCatsAsync();
    Task<CatDto?> GetCatByIdAsync(int id);
    Task<CatDto> CreateCatAsync(CreateCatDto createCatDto);
    Task<CatDto?> UpdateCatAsync(int id, UpdateCatDto updateCatDto);
    Task<bool> DeleteCatAsync(int id);
    Task<IEnumerable<CatDto>> GetAvailableCatsAsync();
    Task<IEnumerable<CatDto>> GetCatsByBreedAsync(string breed);
}