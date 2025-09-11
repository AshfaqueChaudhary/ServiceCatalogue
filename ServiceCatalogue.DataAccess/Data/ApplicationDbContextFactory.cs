using ServiceCatalogue.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ServiceCatalogue.DataAccess.Data
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            // Get environment from command line args or environment variable
            var environment = GetEnvironment(args);
            var connectionString = GetConnectionString(environment);

            optionsBuilder.UseSqlServer(connectionString);

            return new ApplicationDbContext(optionsBuilder.Options);
        }

        private string GetEnvironment(string[] args)
        {
            // Check command line arguments first
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i].Equals("--environment", StringComparison.OrdinalIgnoreCase) ||
                    args[i].Equals("-e", StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }

            // Fall back to environment variable
            return Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        }

        private string GetConnectionString(string environment)
        {
            var basePath = Directory.GetCurrentDirectory();

            // Try to find the API project directory
            var apiProjectPath = Path.Combine(basePath, "..", "ServiceCatalogue.Api");
            if (!Directory.Exists(apiProjectPath))
            {
                // Try different possible paths
                var possiblePaths = new[]
                {
                    Path.Combine(basePath, "ServiceCatalogue.Api"),
                    Path.Combine(basePath, "..", "..", "ServiceCatalogue.Api"),
                    basePath // Fallback to current directory
                };
                
                foreach (var path in possiblePaths)
                {
                    if (Directory.Exists(path) && File.Exists(Path.Combine(path, "appsettings.json")))
                    {
                        apiProjectPath = path;
                        break;
                    }
                }
            }

            var builder = new ConfigurationBuilder()
                .SetBasePath(apiProjectPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables(); // ✅ Fixed: Proper method call

            var configuration = builder.Build();

            // Try multiple connection string keys
            var connectionStringKeys = new[]
            {
                environment == "Production" ? "ProductionConnection" : "DevelopmentConnection",
                "DefaultConnection"
            };
            
            string? connectionString = null;
            foreach (var key in connectionStringKeys)
            {
                connectionString = configuration.GetConnectionString(key);
                if (!string.IsNullOrEmpty(connectionString))
                    break;
            }

            // Fallback connection strings
            if (string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine($"Warning: No connection string found for environment '{environment}'. Using fallback.");
                
                if (environment == "Production")
                {
                    connectionString = "Server=MYXPS\\SQL2022;Database=ServiceCatalogDB_Dev;User Id=CatalogUser;Password=12345678;TrustServerCertificate=True;";
                }
                else
                {
                    connectionString = "Server=MYXPS\\SQL2022;Database=ServiceCatalogDB_Dev;User Id=CatalogUser;Password=12345678;TrustServerCertificate=True;";
                }
            }

            Console.WriteLine($"Using environment: {environment}");
            Console.WriteLine($"Configuration base path: {apiProjectPath}");
            
            return connectionString;
        }
    }
}