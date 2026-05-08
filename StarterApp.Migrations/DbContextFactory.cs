using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using StarterApp.Database.Data;

namespace StarterApp.Migrations;

public class DbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING") ?? "Host=10.0.2.2;Port=5432;Database=appdb;Username=app_user;Password=app_password";
        optionsBuilder.UseNpgsql(connectionString, b => b.MigrationsAssembly("StarterApp.Migrations"));
        return new AppDbContext(optionsBuilder.Options);
    }
}