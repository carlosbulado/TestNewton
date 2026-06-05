using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace TestNewton.Api.Models;

public class Game
{
    public int Id { get; set; }

    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(120)]
    public string Studio { get; set; } = string.Empty;

    [MaxLength(60)]
    public string Genre { get; set; } = string.Empty;

    [MaxLength(60)]
    public string Platform { get; set; } = string.Empty;

    public DateOnly ReleaseDate { get; set; }

    [Precision(10, 2)]
    public decimal Price { get; set; }

    public bool IsMultiplayer { get; set; }

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public DateTime LastUpdatedUtc { get; set; }
}
