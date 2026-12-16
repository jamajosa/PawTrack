using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace PawTrack.Migrator.Data;

public class PawTrackDbContextFactory
    : IDesignTimeDbContextFactory<PawTrackDbContext>
{
    public PawTrackDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var connectionString = configuration
            .GetConnectionString("PawTrackDatabase");

        var optionsBuilder =
            new DbContextOptionsBuilder<PawTrackDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new PawTrackDbContext(optionsBuilder.Options);
    }
}