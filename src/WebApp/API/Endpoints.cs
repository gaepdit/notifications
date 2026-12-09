using WebApp.Database;
using WebApp.DataModels;
using WebApp.Platform;

namespace WebApp.API;

internal static class Endpoints
{
    public static void MapEndpoints(this IEndpointRouteBuilder app)
    {
        // Status endpoints
        app.MapGet("/", () => Results.Ok());

        app.MapGet("/version", () => Results.Ok(new { AppSettings.Version }));

        app.MapGet("/health", async (AppDbContext db) => await db.DbAvailable()
            ? TypedResults.Ok("OK")
            : Results.InternalServerError("Database not available."));

        // Notification endpoints
        app.MapGet("/current", (AppDbContext db) => db.GetCurrentNotificationsAsync());

        app.MapGet("/future", (AppDbContext db) => db.GetCurrentAndFutureNotificationsAsync());
    }
}
