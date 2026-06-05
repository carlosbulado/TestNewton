using TestNewton.Api.Data;
using TestNewton.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace TestNewton.Api.Services;

public class GameService(GameDbContext dbContext) : IGameService
{
    public async Task<BrowseGameResponse> BrowseAsync(string? search, string? sortBy, CancellationToken cancellationToken)
    {
        var baseQuery = dbContext.Games.AsNoTracking();
        var totalCount = await baseQuery.CountAsync(cancellationToken);
        var normalizedSearch = search?.Trim();

        if (!string.IsNullOrWhiteSpace(normalizedSearch))
        {
            var term = normalizedSearch.ToLowerInvariant();
            baseQuery = baseQuery.Where(game =>
                game.Title.ToLower().Contains(term) ||
                game.Studio.ToLower().Contains(term) ||
                game.Platform.ToLower().Contains(term) ||
                game.Genre.ToLower().Contains(term));
        }

        baseQuery = NormalizeSort(sortBy) switch
        {
            "releasedate" => baseQuery.OrderByDescending(game => game.ReleaseDate).ThenBy(game => game.Title),
            "price" => baseQuery.OrderBy(game => game.Price).ThenBy(game => game.Title),
            _ => baseQuery.OrderBy(game => game.Title)
        };

        var games = await baseQuery
            .Select(game => ToListItem(game))
            .ToListAsync(cancellationToken);

        return new BrowseGameResponse
        {
            Games = games,
            TotalCount = totalCount,
            FilteredCount = games.Count
        };
    }

    public async Task<Game?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var game = await dbContext.Games.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return game is null ? null : ToDetail(game);
    }

    public async Task<Game> CreateAsync(Game request, CancellationToken cancellationToken)
    {
        var game = new Game();
        ApplyChanges(game, request);

        dbContext.Games.Add(game);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ToDetail(game);
    }

    public async Task<Game?> UpdateAsync(int id, Game request, CancellationToken cancellationToken)
    {
        var game = await dbContext.Games.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (game is null)
        {
            return null;
        }

        ApplyChanges(game, request);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ToDetail(game);
    }

    private static string NormalizeSort(string? sortBy) =>
        sortBy?.Trim().Replace("_", string.Empty, StringComparison.Ordinal).ToLowerInvariant() ?? "title";

    private static void ApplyChanges(Game game, Game request)
    {
        game.Title = request.Title.Trim();
        game.Genre = request.Genre.Trim();
        game.Studio = request.Studio.Trim();
        game.ReleaseDate = request.ReleaseDate;
        game.Price = decimal.Round(request.Price, 2);
        game.IsMultiplayer = request.IsMultiplayer;
        game.Platform = request.Platform.Trim();
        game.Description = request.Description.Trim();
        game.LastUpdatedUtc = DateTime.UtcNow;
    }

    private static Game ToListItem(Game game) =>
        new()
        {
            Id = game.Id,
            Title = game.Title,
            Studio = game.Studio,
            Genre = game.Genre,
            ReleaseDate = game.ReleaseDate,
            Platform = game.Platform,
            Price = game.Price,
            IsMultiplayer = game.IsMultiplayer
        };

    private static Game ToDetail(Game game) =>
        new()
        {
            Id = game.Id,
            Title = game.Title,
            Studio = game.Studio,
            Genre = game.Genre,
            ReleaseDate = game.ReleaseDate,
            Price = game.Price,
            IsMultiplayer = game.IsMultiplayer,
            Platform = game.Platform,
            Description = game.Description,
            LastUpdatedUtc = game.LastUpdatedUtc
        };

    public async Task<int?> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        return await dbContext.Games.Where(g => g.Id == id).ExecuteDeleteAsync();
    }
}
