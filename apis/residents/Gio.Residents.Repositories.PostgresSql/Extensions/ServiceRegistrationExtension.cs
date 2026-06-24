using Gio.Residents.Repositories.PostgresSql.Entities;
using Gio.Residents.Repositories.PostgresSql.Mappers;
using Microsoft.Extensions.DependencyInjection;
using RepoDb;

namespace Gio.Residents.Repositories.PostgresSql.Extensions;

public static class ServiceRegistrationExtension
{
    private static readonly object BootstrapLock = new();
    private static bool _bootstrapped;

    /// <summary>
    /// Registers the residents persistence layer: AutoMapper profile, the RepoDB
    /// global Postgres bootstrap (idempotent), connection factory (singleton),
    /// unit of work (scoped) and repository (scoped).
    /// </summary>
    public static IServiceCollection AddResidentsRepositories(
        this IServiceCollection services,
        string connectionString)
    {
        BootstrapRepoDb();

        services.AddAutoMapper(typeof(ResidentsMappingProfile).Assembly);
        services.AddSingleton<IResidentsConnectionFactory>(
            _ => new ResidentsConnectionFactory(connectionString));
        services.AddScoped<IResidentsUnitOfWork, ResidentsUnitOfWork>();
        services.AddScoped<IResidentsRepository, ResidentsRepository>();

        return services;
    }

    private static void BootstrapRepoDb()
    {
        if (_bootstrapped)
        {
            return;
        }

        lock (BootstrapLock)
        {
            if (_bootstrapped)
            {
                return;
            }

            GlobalConfiguration.Setup().UsePostgreSql();

            FluentMapper
                .Entity<ResidentEntity>()
                .Table("residents")
                .Primary(e => e.Id)
                .Identity(e => e.Id)
                .Column(e => e.Id, "id")
                .Column(e => e.Name, "name")
                .Column(e => e.TypeId, "type_id");

            _bootstrapped = true;
        }
    }
}
