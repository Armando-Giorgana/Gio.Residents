using Gio.Residents.Api.Extensions;

namespace Gio.Residents.Host.Extensions;

/// <summary>Centralizes service/endpoint registration for every API feature.</summary>
public static class ApiServicesExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddResidents(configuration);
        // Add further features here: services.AddEvents(configuration); ...
        return services;
    }
}
