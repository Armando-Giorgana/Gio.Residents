namespace Gio.Residents.Model.Enums;

/// <summary>
/// Mirrors the <c>resident_types</c> seed (1 = Home, 2 = Department).
/// Backed by <see cref="short"/> to match the <c>type_id SMALLINT</c> column.
/// </summary>
public enum ResidentType : short
{
    Home = 1,
    Department = 2,
}
