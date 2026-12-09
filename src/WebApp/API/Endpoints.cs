using WebApp.Database;
using WebApp.DataModels;
using WebApp.Platform;

namespace WebApp.API;

internal static class Endpoints
{
    public const string MyOriginsPolicy = nameof(MyOriginsPolicy);

    public static void ConfigureCorsPolicy(this IServiceCollection services) =>
        services.AddCors(options => options.AddPolicy(name: MyOriginsPolicy, policy => policy
            .WithOrigins(AppSettings.CorsOrigins).SetIsOriginAllowedToAllowWildcardSubdomains()));

    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder builder)
    {
        // Status endpoints
        builder.MapGet("/", () => Results.Ok());

        builder.MapGet("/version", () => Results.Ok(new { AppSettings.Version }));

        builder.MapGet("/health", async (AppDbContext db) =>
            await db.DbAvailable()
                ? TypedResults.Ok("OK")
                : Results.InternalServerError("Database not available."));

        // Notification endpoints
        builder.MapGet("/current", (AppDbContext db) => db.GetCurrentNotificationsAsync())
            .RequireCors(MyOriginsPolicy);

        builder.MapGet("/current-as-html", async (AppDbContext db) =>
                (await db.GetCurrentNotificationsAsync()).FormatAsHtml())
            .RequireCors(MyOriginsPolicy);

        builder.MapGet("/future", (AppDbContext db) => db.GetCurrentAndFutureNotificationsAsync());

        return builder;
    }
}
