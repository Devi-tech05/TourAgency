using Microsoft.Extensions.DependencyInjection;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.DI;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTourAgencyServices(this IServiceCollection services)
        => services
            .AddScoped<IOrderService, OrderService>()
            .AddScoped<IAdministratorService, AdministratorService>()
            .AddScoped<ITourService, TourService>()
            .AddScoped<ITouristService, TouristService>()
            .AddScoped<ITravelAgentService, TravelAgentService>()
            .AddScoped<IUserService, UserService>();
}
