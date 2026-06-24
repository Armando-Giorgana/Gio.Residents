using FluentValidation;
using Gio.Residents.Api.Validators;

namespace Gio.Residents.Host.Extensions;

/// <summary>Centralizes FluentValidation validator registration for every API feature.</summary>
public static class ModelValidatorExtensions
{
    public static IServiceCollection AddModelValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<ResidentModelValidator>();
        // Add further feature validator assemblies here.
        return services;
    }
}
