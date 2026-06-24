using Gio.Residents.Model.Enums;

namespace Gio.Residents.Model;

/// <summary>
/// The single model used for both request bodies and responses.
/// On create the <see cref="Id"/> is ignored; on update it comes from the route.
/// </summary>
public sealed class ResidentModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Maps to <c>residents.type_id</c>.</summary>
    public ResidentType Type { get; set; }
}
