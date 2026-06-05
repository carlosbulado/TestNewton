using TestNewton.Api.Data;
using TestNewton.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var databaseProvider = builder.Configuration.GetValue<string>("Database:Provider")?.Trim().ToLowerInvariant() ?? "sqlite";
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<GameDbContext>(options =>
{
    if (databaseProvider == "sqlserver")
    {
        var sqlServerConnection = builder.Configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("Connection string 'SqlServer' was not found.");

        options.UseSqlServer(sqlServerConnection);
        return;
    }

    var sqliteConnection = builder.Configuration.GetConnectionString("Sqlite")
        ?? throw new InvalidOperationException("Connection string 'Sqlite' was not found.");

    options.UseSqlite(sqliteConnection);
});

builder.Services.AddScoped<IGameService, GameService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("Angular");

app.UseAuthorization();

app.MapControllers();

app.Run();