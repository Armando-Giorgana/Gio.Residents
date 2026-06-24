using Gio.Residents.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Gio.Residents.Services.Extensions;

public static class ServiceRegistrationExtension
{
    /// <summary>Registers the residents service layer. Repositories are wired separately.</summary>
    public static IServiceCollection AddResidentsServices(this IServiceCollection services)
    {
        services.AddScoped<IResidentsService, ResidentsService>();
        return services;
    }
}
