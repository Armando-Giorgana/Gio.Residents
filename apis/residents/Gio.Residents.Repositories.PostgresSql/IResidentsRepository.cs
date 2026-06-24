using Gio.Residents.Model;

namespace Gio.Residents.Repositories.PostgresSql;

/// <summary>
/// Persistence contract for residents. Lives in the repository project (per D1);
/// consumed by <c>Gio.Residents.Services</c>. Works entirely in terms of
/// <see cref="ResidentModel"/> — entity mapping is internal to the repository.
/// </summary>
public interface IResidentsRepository
{
    Task<IEnumerable<ResidentModel>> GetAllAsync(CancellationToken ct = default);

    Task<ResidentModel?> GetAsync(int id, CancellationToken ct = default);

    Task<ResidentModel> CreateAsync(ResidentModel model, CancellationToken ct = default);

    Task<ResidentModel?> UpdateAsync(int id, ResidentModel model, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
