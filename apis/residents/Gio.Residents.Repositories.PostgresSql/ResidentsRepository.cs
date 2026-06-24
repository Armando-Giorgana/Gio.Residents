using AutoMapper;
using Gio.Residents.Model;
using Gio.Residents.Repositories.PostgresSql.Entities;
using RepoDb;

namespace Gio.Residents.Repositories.PostgresSql;

/// <inheritdoc cref="IResidentsRepository" />
public sealed class ResidentsRepository : IResidentsRepository
{
    private readonly IResidentsUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ResidentsRepository(IResidentsUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ResidentModel>> GetAllAsync(CancellationToken ct = default)
    {
        var entities = await _unitOfWork.Connection.QueryAllAsync<ResidentEntity>(
            transaction: _unitOfWork.Transaction,
            cancellationToken: ct);

        return _mapper.Map<IEnumerable<ResidentModel>>(entities);
    }

    public async Task<ResidentModel?> GetAsync(int id, CancellationToken ct = default)
    {
        var entities = await _unitOfWork.Connection.QueryAsync<ResidentEntity>(
            e => e.Id == id,
            transaction: _unitOfWork.Transaction,
            cancellationToken: ct);

        var entity = entities.FirstOrDefault();
        return entity is null ? null : _mapper.Map<ResidentModel>(entity);
    }

    public async Task<ResidentModel> CreateAsync(ResidentModel model, CancellationToken ct = default)
    {
        var entity = _mapper.Map<ResidentEntity>(model);

        var id = await _unitOfWork.Connection.InsertAsync<ResidentEntity, int>(
            entity,
            transaction: _unitOfWork.Transaction,
            cancellationToken: ct);

        entity.Id = id;
        return _mapper.Map<ResidentModel>(entity);
    }

    public async Task<ResidentModel?> UpdateAsync(int id, ResidentModel model, CancellationToken ct = default)
    {
        var entity = _mapper.Map<ResidentEntity>(model);
        entity.Id = id;

        var affected = await _unitOfWork.Connection.UpdateAsync<ResidentEntity>(
            entity,
            transaction: _unitOfWork.Transaction,
            cancellationToken: ct);

        return affected == 0 ? null : _mapper.Map<ResidentModel>(entity);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var affected = await _unitOfWork.Connection.DeleteAsync<ResidentEntity>(
            id,
            transaction: _unitOfWork.Transaction,
            cancellationToken: ct);

        return affected > 0;
    }
}
