using Gio.Residents.Interfaces;
using Gio.Residents.Model;
using Gio.Residents.Model.Enums;
using Gio.Residents.Repositories.PostgresSql;

namespace Gio.Residents.Services;

/// <summary>
/// Implements <see cref="IResidentsService"/> over <see cref="IResidentsRepository"/>.
/// Owns the transaction boundary for writes (commit on success, rollback on failure)
/// and enforces domain rules. Holds no SQL.
/// </summary>
public sealed class ResidentsService : IResidentsService
{
    private readonly IResidentsRepository _repository;
    private readonly IResidentsUnitOfWork _unitOfWork;

    public ResidentsService(IResidentsRepository repository, IResidentsUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public Task<IEnumerable<ResidentModel>> GetAllAsync(CancellationToken ct = default)
        => _repository.GetAllAsync(ct);

    public Task<ResidentModel?> GetAsync(int id, CancellationToken ct = default)
        => _repository.GetAsync(id, ct);

    public Task<ResidentModel> CreateAsync(ResidentModel model, CancellationToken ct = default)
    {
        EnsureKnownType(model.Type);
        return InTransactionAsync(() => _repository.CreateAsync(model, ct));
    }

    public Task<ResidentModel?> UpdateAsync(int id, ResidentModel model, CancellationToken ct = default)
    {
        EnsureKnownType(model.Type);
        return InTransactionAsync(() => _repository.UpdateAsync(id, model, ct));
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        => InTransactionAsync(() => _repository.DeleteAsync(id, ct));

    private async Task<T> InTransactionAsync<T>(Func<Task<T>> operation)
    {
        _unitOfWork.Begin();
        try
        {
            var result = await operation();
            _unitOfWork.Commit();
            return result;
        }
        catch
        {
            _unitOfWork.Rollback();
            throw;
        }
    }

    private static void EnsureKnownType(ResidentType type)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown resident type.");
        }
    }
}
