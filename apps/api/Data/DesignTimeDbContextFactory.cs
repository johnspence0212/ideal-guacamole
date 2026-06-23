using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Api.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory()))
            .AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var provider = configuration.GetSection("Database")["Provider"] ?? "Sqlite";
        var connectionString = configuration.GetSection("Database")["ConnectionString"]
            ?? "Data Source=app.db";

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        switch (provider.ToLowerInvariant())
        {
            case "postgresql":
                optionsBuilder.UseNpgsql(connectionString);
                break;
            case "sqlserver":
                optionsBuilder.UseSqlServer(connectionString);
                break;
            default:
                optionsBuilder.UseSqlite(connectionString);
                break;
        }

        return new AppDbContext(optionsBuilder.Options);
    }
}
