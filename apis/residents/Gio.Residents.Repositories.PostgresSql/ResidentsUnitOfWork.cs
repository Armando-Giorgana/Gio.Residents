using System.Data;

namespace Gio.Residents.Repositories.PostgresSql;

/// <inheritdoc cref="IResidentsUnitOfWork" />
public sealed class ResidentsUnitOfWork : IResidentsUnitOfWork
{
    private readonly IResidentsConnectionFactory _connectionFactory;
    private IDbConnection? _connection;
    private IDbTransaction? _transaction;
    private bool _disposed;

    public ResidentsUnitOfWork(IResidentsConnectionFactory connectionFactory)
        => _connectionFactory = connectionFactory;

    public IDbConnection Connection
    {
        get
        {
            if (_connection is null)
            {
                _connection = _connectionFactory.CreateConnection();
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }
            }

            return _connection;
        }
    }

    public IDbTransaction? Transaction => _transaction;

    public void Begin() => _transaction ??= Connection.BeginTransaction();

    public void Commit()
    {
        try
        {
            _transaction?.Commit();
        }
        finally
        {
            DisposeTransaction();
        }
    }

    public void Rollback()
    {
        try
        {
            _transaction?.Rollback();
        }
        finally
        {
            DisposeTransaction();
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _transaction?.Dispose();
        _connection?.Dispose();
        _disposed = true;
    }

    private void DisposeTransaction()
    {
        _transaction?.Dispose();
        _transaction = null;
    }
}
