using System.Data;

namespace Gio.Residents.Repositories.PostgresSql;

/// <summary>
/// Owns the per-request connection and transaction. The transaction is committed
/// only when every operation in the request succeeds; otherwise it is rolled back.
/// </summary>
public interface IResidentsUnitOfWork : IDisposable
{
    IDbConnection Connection { get; }

    IDbTransaction? Transaction { get; }

    void Begin();

    void Commit();

    void Rollback();
}
