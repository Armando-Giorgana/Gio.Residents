namespace Gio.Residents.Repositories.PostgresSql.Entities;

/// <summary>
/// Row representation of the <c>residents</c> table. Plain POCO — table and
/// column mapping (snake_case) is configured centrally via RepoDB's
/// <c>FluentMapper</c> in <c>ServiceRegistrationExtension</c>.
/// </summary>
public sealed class ResidentEntity
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public short TypeId { get; set; }
}
