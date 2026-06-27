using Microsoft.Extensions.Configuration;

namespace TourAgency.Repositories.Tests.Configuration
{
    public static class ConfigureManager
    {
        static ConfigureManager()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            Configuration = builder.Build();
            ConnectionString = Configuration
                               .GetConnectionString("DefaultConnection")!;

            if (string.IsNullOrEmpty(ConnectionString)) 
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured in appsettings.json.");
            } 
        }

        public static IConfiguration Configuration { get; }

        public static string ConnectionString { get; }
    }
}
