using Gio.Residents.Model;

namespace Gio.Residents.Interfaces;

/// <summary>
/// Application-facing contract consumed by the Api. Implemented in
/// <c>Gio.Residents.Services</c>. Returns <c>null</c>/<c>false</c> for "not found"
/// so the Api can translate to 404 without throwing.
/// </summary>
public interface IResidentsService
{
    Task<IEnumerable<ResidentModel>> GetAllAsync(CancellationToken ct = default);

    Task<ResidentModel?> GetAsync(int id, CancellationToken ct = default);

    Task<ResidentModel> CreateAsync(ResidentModel model, CancellationToken ct = default);

    Task<ResidentModel?> UpdateAsync(int id, ResidentModel model, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
