using Gio.Residents.Api.Extensions;

namespace Gio.Residents.Host.Extensions;

/// <summary>Centralizes Minimal-API route mapping for every API feature.</summary>
public static class ApiRoutingExtensions
{
    public static WebApplication MapApiRoutes(this WebApplication app)
    {
        app.MapResidents();
        // Add further features here: app.MapEvents(); ...
        return app;
    }
}
