using Domain.Database;
using Domain.Models;
using Notifications.Platform;

namespace API.Platform;

internal static class Endpoints
{
    public static void MapEndpoints(this IEndpointRouteBuilder app)
    {
        // Status endpoints

        app.MapGet("/", () => Results.Ok());

        app.MapGet("/version", () => Results.Ok(new { AppSettings.Version }));

        app.MapGet("/health", async (AppDbContext db) => await db.DbAvailable()
            ? Results.Ok("OK")
            : Results.InternalServerError("Database not available."));

        // Public endpoints

        app.MapGet("/current", (AppDbContext db) => db.GetCurrentNotificationsAsync());

        app.MapGet("/future", (AppDbContext db) => db.GetFutureNotificationsAsync());

        // Admin endpoints (API key required)

        app.MapGet("/check-api-auth", () => Results.Ok()).RequireAuthorization(AppSettings.ApiKeys);

        app.MapGet("/all", (AppDbContext db) => db.GetAllNotifications()).RequireAuthorization(AppSettings.ApiKeys);

        app.MapPost("/add", async (CreateNotificationDto resource, AppDbContext db) =>
        {
            var result = await db.AddNotification(resource);
            return result.Notification is null
                ? Results.BadRequest(result.Errors)
                : Results.Ok(result.Notification);
        }).RequireAuthorization(AppSettings.ApiKeys);

        app.MapPost("/deactivate", async (DeactivateNotificationDto resource, AppDbContext db) =>
        {
            var result = await db.DeactivateNotification(resource);
            return result.Notification is null
                ? Results.BadRequest(result.Errors)
                : Results.Ok(result.Notification);
        }).RequireAuthorization(AppSettings.ApiKeys);
    }
}
