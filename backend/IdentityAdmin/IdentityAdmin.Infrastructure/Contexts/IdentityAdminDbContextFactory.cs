using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace IdentityAdmin.Infrastructure.Contexts
{
    /// <summary>
    /// Design-time factory for IdentityAdminDbContext to support EF Core tools (migrations, etc).
    /// Reads connection string from IdentityAdmin.API/appsettings.Development.json.
    /// </summary>
    public class IdentityAdminDbContextFactory : IDesignTimeDbContextFactory<IdentityAdminDbContext>
    {
        public IdentityAdminDbContext CreateDbContext(string[] args)
        {
            // Build configuration from appsettings.json and appsettings.Development.json
            var basePath = Directory.GetCurrentDirectory();
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            
            var optionsBuilder = new DbContextOptionsBuilder<IdentityAdminDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new IdentityAdminDbContext(optionsBuilder.Options);
        }
    }
}