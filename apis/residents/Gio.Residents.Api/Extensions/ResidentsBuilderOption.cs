namespace Gio.Residents.Api.Extensions;

/// <summary>
/// Supplies the residents PostgreSQL connection string (from
/// <c>ConnectionStrings:Residents</c>) to the repository registration.
/// </summary>
public sealed class ResidentsBuilderOption
{
    public const string ConnectionStringName = "Residents";

    public string ConnectionString { get; set; } = string.Empty;
}
