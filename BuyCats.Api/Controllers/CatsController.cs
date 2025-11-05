using BuyCats.Api.DTOs;
using BuyCats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuyCats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatsController : ControllerBase
{
    private readonly ICatService _catService;
    private readonly ILogger<CatsController> _logger;

    public CatsController(ICatService catService, ILogger<CatsController> logger)
    {
        _catService = catService;
        _logger = logger;
    }

    /// <summary>
    /// Get all cats
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CatDto>>> GetAllCats()
    {
        try
        {
            var cats = await _catService.GetAllCatsAsync();
            return Ok(cats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all cats");
            return StatusCode(500, "An error occurred while retrieving cats");
        }
    }

    /// <summary>
    /// Get cat by ID
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<CatDto>> GetCat(int id)
    {
        try
        {
            var cat = await _catService.GetCatByIdAsync(id);
            if (cat == null)
            {
                return NotFound($"Cat with ID {id} not found");
            }

            return Ok(cat);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cat with ID {CatId}", id);
            return StatusCode(500, "An error occurred while retrieving the cat");
        }
    }

    /// <summary>
    /// Create a new cat - Requires Authentication
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<CatDto>> CreateCat([FromBody] CreateCatDto createCatDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var cat = await _catService.CreateCatAsync(createCatDto);
            return CreatedAtAction(nameof(GetCat), new { id = cat.Id }, cat);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating new cat");
            return StatusCode(500, "An error occurred while creating the cat");
        }
    }

    /// <summary>
    /// Update an existing cat - Requires Authentication
    /// </summary>
    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<CatDto>> UpdateCat(int id, [FromBody] UpdateCatDto updateCatDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var cat = await _catService.UpdateCatAsync(id, updateCatDto);
            if (cat == null)
            {
                return NotFound($"Cat with ID {id} not found");
            }

            return Ok(cat);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating cat with ID {CatId}", id);
            return StatusCode(500, "An error occurred while updating the cat");
        }
    }

    /// <summary>
    /// Delete a cat - Requires Authentication
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteCat(int id)
    {
        try
        {
            var result = await _catService.DeleteCatAsync(id);
            if (!result)
            {
                return NotFound($"Cat with ID {id} not found");
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting cat with ID {CatId}", id);
            return StatusCode(500, "An error occurred while deleting the cat");
        }
    }

    /// <summary>
    /// Get only available cats
    /// </summary>
    [HttpGet("available")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CatDto>>> GetAvailableCats()
    {
        try
        {
            var cats = await _catService.GetAvailableCatsAsync();
            return Ok(cats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving available cats");
            return StatusCode(500, "An error occurred while retrieving available cats");
        }
    }

    /// <summary>
    /// Get cats by breed
    /// </summary>
    [HttpGet("breed/{breed}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CatDto>>> GetCatsByBreed(string breed)
    {
        try
        {
            var cats = await _catService.GetCatsByBreedAsync(breed);
            return Ok(cats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cats by breed {Breed}", breed);
            return StatusCode(500, "An error occurred while retrieving cats by breed");
        }
    }
}