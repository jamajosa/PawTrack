using Microsoft.EntityFrameworkCore;
using PawTrack.Migrator.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Configure database
builder.Services.AddDbContext<PawTrackDbContext>(options =>
{
    var connectionString = builder.Configuration
        .GetConnectionString("PawTrackDatabase");

    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException(
            "PawTrackDatabase connection string is missing!"
        );
    }

    options.UseSqlServer(connectionString);
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AngularClient");

app.MapControllers();

app.Run();