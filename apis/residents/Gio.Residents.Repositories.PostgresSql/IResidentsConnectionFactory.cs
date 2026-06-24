using System.Data;

namespace Gio.Residents.Repositories.PostgresSql;

/// <summary>Creates connections to the residents PostgreSQL database.</summary>
public interface IResidentsConnectionFactory
{
    IDbConnection CreateConnection();
}
