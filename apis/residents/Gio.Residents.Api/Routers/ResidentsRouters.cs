using Gio.Residents.Api.Endpoints;
using Gio.Residents.Api.Extensions;
using Gio.Residents.Model;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Gio.Residents.Api.Routers;

/// <summary>Defines the residents Minimal-API routes under <c>/residents</c>.</summary>
public static class ResidentsRouters
{
    public static IEndpointRouteBuilder MapResidentsRoutes(this IEndpointRouteBuilder endpoints)
    {
        var residents = endpoints.MapGroup("/residents").WithTags("Residents");

        residents.MapGet("/", (IResidentsEndpoint endpoint, CancellationToken ct)
            => endpoint.GetAllAsync(ct));

        residents.MapGet("/{id:int}", (int id, IResidentsEndpoint endpoint, CancellationToken ct)
            => endpoint.GetAsync(id, ct));

        residents.MapPost("/", (ResidentModel model, IResidentsEndpoint endpoint, CancellationToken ct)
                => endpoint.CreateAsync(model, ct))
            .AddEndpointFilter<ValidationFilter<ResidentModel>>();

        residents.MapPut("/{id:int}", (int id, ResidentModel model, IResidentsEndpoint endpoint, CancellationToken ct)
                => endpoint.UpdateAsync(id, model, ct))
            .AddEndpointFilter<ValidationFilter<ResidentModel>>();

        residents.MapDelete("/{id:int}", (int id, IResidentsEndpoint endpoint, CancellationToken ct)
            => endpoint.DeleteAsync(id, ct));

        return endpoints;
    }
}
