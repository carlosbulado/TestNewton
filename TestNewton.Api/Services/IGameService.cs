using TestNewton.Api.Models;

namespace TestNewton.Api.Services;

public interface IGameService
{
    Task<BrowseGameResponse> BrowseAsync(string? search, string? sortBy, CancellationToken cancellationToken);
    Task<Game?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Game> CreateAsync(Game request, CancellationToken cancellationToken);
    Task<Game?> UpdateAsync(int id, Game request, CancellationToken cancellationToken);
    Task<int?> DeleteAsync(int id, CancellationToken cancellationToken);
}

public class BrowseGameResponse
{
    public required IReadOnlyList<Game> Games { get; init; }
    public int TotalCount { get; init; }
    public int FilteredCount { get; init; }
}