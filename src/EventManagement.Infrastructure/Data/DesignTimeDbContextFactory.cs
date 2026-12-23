using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EventManagement.Infrastructure.Data;

/// <summary>
/// Factory para crear el DbContext en tiempo de diseño (migraciones).
/// Se utiliza por `dotnet ef migrations` cuando no se puede resolver el DI host.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var apiDirectory = Directory.Exists(Path.Combine(currentDirectory, "src", "EventManagement.API"))
            ? Path.Combine(currentDirectory, "src", "EventManagement.API")
            : Path.GetFullPath(Path.Combine(currentDirectory, "../EventManagement.API"));

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            connectionString = "Server=localhost;Port=3306;Database=weetout;";

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseMySQL(
            connectionString,
            options => options.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));

        return new AppDbContext(optionsBuilder.Options);
    }
}
