using TestNewton.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace TestNewton.Api.Data;

public class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(entity =>
        {
            entity.Property(game => game.Price).HasPrecision(10, 2);
            entity.HasIndex(game => new { game.Title }).IsUnique();
        });
    }
}


//CREATE TABLE Games (Id INTEGER PRIMARY KEY, Title TEXT, Studio TEXT, Genre TEXT, Platform TEXT, ReleaseDate DATETIME, Price REAL, IsMultiplayer INTEGER DEFAULT 0, Description TEXT, LastUpdatedUtc DATETIME);
///Users/cjb/Documents/TestForNewton_2/TestNewton.Api/Data/testnewtongame.db