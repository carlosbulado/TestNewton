using Microsoft.EntityFrameworkCore;
using TestNewton.Api.Data;
using TestNewton.Api.Models;
using TestNewton.Api.Services;

namespace TestNewton.Api.Tests;

public class GameTest
{
    [Fact]
    public async Task BrowseAsyncTest()
    {
        await using var dbContext = CreateDbContext();
        var service = new GameService(dbContext);
        await service.CreateAsync(BuildGame(1, "Dead Cells", "Motion Twin", "Action", "PC"), CancellationToken.None);
        await service.CreateAsync(BuildGame(2, "Celeste", "Extremely OK Games", "Platformer", "Switch"), CancellationToken.None);
        await service.CreateAsync(BuildGame(3, "Children of Morta", "Dead Mage", "Action RPG", "PC"), CancellationToken.None);

        var result = await service.BrowseAsync("extremely", null, CancellationToken.None);

        Assert.Equal(3, result.TotalCount);
        Assert.Equal(1, result.FilteredCount);
        Assert.Equal("Celeste", result.Games[0].Title);
    }

    [Fact]
    public async Task CreateAsyncTest()
    {
        await using var dbContext = CreateDbContext();
        var service = new GameService(dbContext);
        var request = new Game
        {
            Title = " Tunic ",
            Studio = " Finji ",
            Genre = "Adventure",
            Platform = "PC",
            ReleaseDate = new DateOnly(2022, 3, 16),
            Price = 29.995m,
            IsMultiplayer = false,
            Description = "Explore a mysterious world, solve layered puzzles, and uncover an old fox legend one page at a time."
        };

        var created = await service.CreateAsync(request, CancellationToken.None);

        Assert.True(created.Id > 0);
        Assert.Equal("Tunic", created.Title);
        Assert.Equal(30.00m, created.Price);
        Assert.Single(dbContext.Games);
    }

    private static GameDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<GameDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        return new GameDbContext(options);
    }

    private static Game BuildGame(int id, string title, string studio, string genre, string platform) =>
        new Game()
        {
            Id = id,
            Title = title,
            Studio = studio,
            Genre = genre,
            Platform = platform,
            ReleaseDate = new DateOnly(2024, 1, 1),
            Price = 29.99m,
            Description = "A seeded test game description that is comfortably long enough for validation.",
            LastUpdatedUtc = DateTime.UtcNow
        };
}