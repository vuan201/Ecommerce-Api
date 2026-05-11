using ECommerce.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ECommerce.Infrastructure.Persistence;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var provider   = Environment.GetEnvironmentVariable("DB_PROVIDER")    ?? "SqlServer";
        var connection = Environment.GetEnvironmentVariable("DB_CONNECTION")   ?? "Server=localhost;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

        switch (provider)
        {
            case "PostgreSQL":
                optionsBuilder.UseNpgsql(connection);
                break;
            case "Sqlite":
                optionsBuilder.UseSqlite(connection);
                break;
            default:
                optionsBuilder.UseSqlServer(connection);
                break;
        }

        return new ApplicationDbContext(optionsBuilder.Options, new AuditableEntityInterceptor());
    }
}
