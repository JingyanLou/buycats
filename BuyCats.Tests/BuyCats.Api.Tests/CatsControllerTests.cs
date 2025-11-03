using BuyCats.Api.Controllers;
using BuyCats.Api.DTOs;
using BuyCats.Api.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace BuyCats.Api.Tests;

public class CatsControllerTests
{
    private readonly Mock<ICatService> _mockCatService;
    private readonly Mock<ILogger<CatsController>> _mockLogger;
    private readonly CatsController _controller;

    public CatsControllerTests()
    {
        _mockCatService = new Mock<ICatService>();
        _mockLogger = new Mock<ILogger<CatsController>>();
        _controller = new CatsController(_mockCatService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAllCats_WhenCatsExist_ReturnsOkWithCats()
    {
        // Arrange
        var cats = new List<CatDto>
        {
            new() { Id = 1, Name = "Whiskers", Breed = "Persian", Age = 3, Price = 500 },
            new() { Id = 2, Name = "Mittens", Breed = "Siamese", Age = 2, Price = 600 }
        };
        _mockCatService.Setup(x => x.GetAllCatsAsync()).ReturnsAsync(cats);

        // Act
        var result = await _controller.GetAllCats();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(cats);
    }

    [Fact]
    public async Task GetAllCats_WhenServiceThrows_ReturnsInternalServerError()
    {
        // Arrange
        _mockCatService.Setup(x => x.GetAllCatsAsync()).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetAllCats();

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task GetCat_WhenCatExists_ReturnsOkWithCat()
    {
        // Arrange
        var catId = 1;
        var cat = new CatDto { Id = catId, Name = "Whiskers", Breed = "Persian", Age = 3, Price = 500 };
        _mockCatService.Setup(x => x.GetCatByIdAsync(catId)).ReturnsAsync(cat);

        // Act
        var result = await _controller.GetCat(catId);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(cat);
    }

    [Fact]
    public async Task GetCat_WhenCatDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var catId = 999;
        _mockCatService.Setup(x => x.GetCatByIdAsync(catId)).ReturnsAsync((CatDto?)null);

        // Act
        var result = await _controller.GetCat(catId);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult!.Value.Should().Be($"Cat with ID {catId} not found");
    }

    [Fact]
    public async Task GetCat_WhenServiceThrows_ReturnsInternalServerError()
    {
        // Arrange
        var catId = 1;
        _mockCatService.Setup(x => x.GetCatByIdAsync(catId)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetCat(catId);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task CreateCat_WithValidData_ReturnsCreatedAtAction()
    {
        // Arrange
        var createCatDto = new CreateCatDto 
        { 
            Name = "Fluffy", 
            Breed = "Maine Coon", 
            Age = 2, 
            Price = 800,
            Description = "Beautiful cat"
        };
        var createdCat = new CatDto 
        { 
            Id = 1, 
            Name = createCatDto.Name, 
            Breed = createCatDto.Breed, 
            Age = createCatDto.Age, 
            Price = createCatDto.Price,
            Description = createCatDto.Description,
            IsAvailable = true
        };
        _mockCatService.Setup(x => x.CreateCatAsync(createCatDto)).ReturnsAsync(createdCat);

        // Act
        var result = await _controller.CreateCat(createCatDto);

        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult!.Value.Should().BeEquivalentTo(createdCat);
        createdResult.ActionName.Should().Be(nameof(CatsController.GetCat));
        createdResult.RouteValues!["id"].Should().Be(createdCat.Id);
    }

    [Fact]
    public async Task CreateCat_WhenServiceThrows_ReturnsInternalServerError()
    {
        // Arrange
        var createCatDto = new CreateCatDto { Name = "Test", Breed = "Test", Age = 1, Price = 100 };
        _mockCatService.Setup(x => x.CreateCatAsync(createCatDto)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.CreateCat(createCatDto);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task UpdateCat_WithValidData_ReturnsOkWithUpdatedCat()
    {
        // Arrange
        var catId = 1;
        var updateCatDto = new UpdateCatDto { Name = "Updated Name", Price = 900 };
        var updatedCat = new CatDto 
        { 
            Id = catId, 
            Name = "Updated Name", 
            Breed = "Persian", 
            Age = 3, 
            Price = 900,
            IsAvailable = true
        };
        _mockCatService.Setup(x => x.UpdateCatAsync(catId, updateCatDto)).ReturnsAsync(updatedCat);

        // Act
        var result = await _controller.UpdateCat(catId, updateCatDto);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(updatedCat);
    }

    [Fact]
    public async Task UpdateCat_WhenCatDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var catId = 999;
        var updateCatDto = new UpdateCatDto { Name = "Updated Name" };
        _mockCatService.Setup(x => x.UpdateCatAsync(catId, updateCatDto)).ReturnsAsync((CatDto?)null);

        // Act
        var result = await _controller.UpdateCat(catId, updateCatDto);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult!.Value.Should().Be($"Cat with ID {catId} not found");
    }

    [Fact]
    public async Task UpdateCat_WhenServiceThrows_ReturnsInternalServerError()
    {
        // Arrange
        var catId = 1;
        var updateCatDto = new UpdateCatDto { Name = "Test" };
        _mockCatService.Setup(x => x.UpdateCatAsync(catId, updateCatDto)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.UpdateCat(catId, updateCatDto);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task DeleteCat_WhenCatExists_ReturnsNoContent()
    {
        // Arrange
        var catId = 1;
        _mockCatService.Setup(x => x.DeleteCatAsync(catId)).ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteCat(catId);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task DeleteCat_WhenCatDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var catId = 999;
        _mockCatService.Setup(x => x.DeleteCatAsync(catId)).ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteCat(catId);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult!.Value.Should().Be($"Cat with ID {catId} not found");
    }

    [Fact]
    public async Task DeleteCat_WhenServiceThrows_ReturnsInternalServerError()
    {
        // Arrange
        var catId = 1;
        _mockCatService.Setup(x => x.DeleteCatAsync(catId)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.DeleteCat(catId);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task GetAvailableCats_WhenCatsExist_ReturnsOkWithAvailableCats()
    {
        // Arrange
        var availableCats = new List<CatDto>
        {
            new() { Id = 1, Name = "Whiskers", Breed = "Persian", Age = 3, Price = 500, IsAvailable = true },
            new() { Id = 3, Name = "Shadow", Breed = "Black Cat", Age = 1, Price = 300, IsAvailable = true }
        };
        _mockCatService.Setup(x => x.GetAvailableCatsAsync()).ReturnsAsync(availableCats);

        // Act
        var result = await _controller.GetAvailableCats();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(availableCats);
    }

    [Fact]
    public async Task GetAvailableCats_WhenServiceThrows_ReturnsInternalServerError()
    {
        // Arrange
        _mockCatService.Setup(x => x.GetAvailableCatsAsync()).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetAvailableCats();

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task GetCatsByBreed_WithValidBreed_ReturnsOkWithCats()
    {
        // Arrange
        var breed = "Persian";
        var persianCats = new List<CatDto>
        {
            new() { Id = 1, Name = "Whiskers", Breed = breed, Age = 3, Price = 500 },
            new() { Id = 4, Name = "Princess", Breed = breed, Age = 5, Price = 700 }
        };
        _mockCatService.Setup(x => x.GetCatsByBreedAsync(breed)).ReturnsAsync(persianCats);

        // Act
        var result = await _controller.GetCatsByBreed(breed);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        okResult!.Value.Should().BeEquivalentTo(persianCats);
    }

    [Fact]
    public async Task GetCatsByBreed_WhenServiceThrows_ReturnsInternalServerError()
    {
        // Arrange
        var breed = "Persian";
        _mockCatService.Setup(x => x.GetCatsByBreedAsync(breed)).ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetCatsByBreed(breed);

        // Assert
        result.Result.Should().BeOfType<ObjectResult>();
        var objectResult = result.Result as ObjectResult;
        objectResult!.StatusCode.Should().Be(500);
    }
}