using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TourAgency.Repositories.Database;
using TourAgency.Repositories.Repositories;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.DI;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTourAgencyRepositories(
        this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TourAgencyDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
