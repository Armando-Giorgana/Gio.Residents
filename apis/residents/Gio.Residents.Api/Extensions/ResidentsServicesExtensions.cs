using Gio.Residents.Api.Endpoints;
using Gio.Residents.Repositories.PostgresSql.Extensions;
using Gio.Residents.Services.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Gio.Residents.Api.Extensions;

/// <summary>
/// Composes the residents feature: endpoints + service layer + persistence layer.
/// </summary>
public static class ResidentsServicesExtensions
{
    public static IServiceCollection AddResidents(this IServiceCollection services, IConfiguration configuration)
    {
        var option = new ResidentsBuilderOption
        {
            ConnectionString = configuration.GetConnectionString(ResidentsBuilderOption.ConnectionStringName)
                ?? throw new InvalidOperationException(
                    $"Missing connection string '{ResidentsBuilderOption.ConnectionStringName}'."),
        };

        services
            .AddResidentsRepositories(option.ConnectionString)
            .AddResidentsServices();

        services.AddScoped<IResidentsEndpoint, ResidentsEndpoint>();

        return services;
    }
}
