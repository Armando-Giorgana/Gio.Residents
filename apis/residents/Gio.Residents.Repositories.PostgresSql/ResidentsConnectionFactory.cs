using System.Data;
using Npgsql;

namespace Gio.Residents.Repositories.PostgresSql;

/// <inheritdoc cref="IResidentsConnectionFactory" />
public sealed class ResidentsConnectionFactory : IResidentsConnectionFactory
{
    private readonly string _connectionString;

    public ResidentsConnectionFactory(string connectionString)
        => _connectionString = connectionString;

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}
