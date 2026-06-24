using Gio.Residents.Api.Routers;
using Microsoft.AspNetCore.Routing;

namespace Gio.Residents.Api.Extensions;

/// <summary>Thin entry point the Host calls to map the residents routes.</summary>
public static class ResidentsRoutesExtensions
{
    public static IEndpointRouteBuilder MapResidents(this IEndpointRouteBuilder endpoints)
        => endpoints.MapResidentsRoutes();
}
