using Gio.Residents.Interfaces;
using Gio.Residents.Model;
using Microsoft.AspNetCore.Http;

namespace Gio.Residents.Api.Endpoints;

/// <summary>Translates service results into HTTP responses. The only HTTP-aware layer.</summary>
public interface IResidentsEndpoint
{
    Task<IResult> GetAllAsync(CancellationToken ct);

    Task<IResult> GetAsync(int id, CancellationToken ct);

    Task<IResult> CreateAsync(ResidentModel model, CancellationToken ct);

    Task<IResult> UpdateAsync(int id, ResidentModel model, CancellationToken ct);

    Task<IResult> DeleteAsync(int id, CancellationToken ct);
}

/// <inheritdoc cref="IResidentsEndpoint" />
public sealed class ResidentsEndpoint : IResidentsEndpoint
{
    private readonly IResidentsService _service;

    public ResidentsEndpoint(IResidentsService service) => _service = service;

    public async Task<IResult> GetAllAsync(CancellationToken ct)
        => TypedResults.Ok(await _service.GetAllAsync(ct));

    public async Task<IResult> GetAsync(int id, CancellationToken ct)
    {
        var resident = await _service.GetAsync(id, ct);
        return resident is null ? TypedResults.NotFound() : TypedResults.Ok(resident);
    }

    public async Task<IResult> CreateAsync(ResidentModel model, CancellationToken ct)
    {
        var created = await _service.CreateAsync(model, ct);
        return TypedResults.Created($"/residents/{created.Id}", created);
    }

    public async Task<IResult> UpdateAsync(int id, ResidentModel model, CancellationToken ct)
    {
        var updated = await _service.UpdateAsync(id, model, ct);
        return updated is null ? TypedResults.NotFound() : TypedResults.Ok(updated);
    }

    public async Task<IResult> DeleteAsync(int id, CancellationToken ct)
    {
        var deleted = await _service.DeleteAsync(id, ct);
        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }
}
