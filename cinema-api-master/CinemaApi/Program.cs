using Microsoft.EntityFrameworkCore;
using CinemaApi.Data;
using CinemaApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<CinemaDbContext>(options =>
{
    options.UseInMemoryDatabase("CinemaDb");
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();

    if (!db.Movies.Any())
    {
        db.Movies.AddRange(
            new Movie { Id = 1, Title = "Inception", Genre = "Sci-Fi", DurationMinutes = 148 },
            new Movie { Id = 2, Title = "The Dark Knight", Genre = "Action", DurationMinutes = 152 },
            new Movie { Id = 3, Title = "Interstellar", Genre = "Sci-Fi", DurationMinutes = 169 },
            new Movie { Id = 4, Title = "The Godfather", Genre = "Crime", DurationMinutes = 175 },
            new Movie { Id = 5, Title = "Pulp Fiction", Genre = "Crime", DurationMinutes = 154 },
            new Movie { Id = 6, Title = "Forrest Gump", Genre = "Drama", DurationMinutes = 142 },
            new Movie { Id = 7, Title = "The Matrix", Genre = "Sci-Fi", DurationMinutes = 136 },
            new Movie { Id = 8, Title = "Gladiator", Genre = "Action", DurationMinutes = 155 }
        );

        db.SaveChanges();
    }
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();

    if (!db.Sessions.Any())
    {
        db.Sessions.AddRange(
            new Session
            {
                Id = 1,
                MovieId = 1,
                StartTime = new DateTime(2026, 6, 10, 18, 30, 0),
                Hall = "Hall 1"
            },
            new Session
            {
                Id = 2,
                MovieId = 2,
                StartTime = new DateTime(2026, 6, 10, 21, 00, 0),
                Hall = "Hall 2"
            },
            new Session
            {
                Id = 3,
                MovieId = 3,
                StartTime = new DateTime(2026, 6, 11, 16, 00, 0),
                Hall = "Hall 1"
            },
            new Session
            {
                Id = 4,
                MovieId = 4,
                StartTime = new DateTime(2026, 6, 11, 19, 30, 0),
                Hall = "Hall 3"
            },
            new Session
            {
                Id = 5,
                MovieId = 5,
                StartTime = new DateTime(2026, 6, 12, 20, 00, 0),
                Hall = "Hall 2"
            }
        );

        db.SaveChanges();
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();