using System.Reflection;

namespace WebApp.Platform;

internal static class AppSettings
{
    public static DevOptions DevOptions { get; } = new();

    public static string? Version { get; } = GetVersion();
    public static string[] CorsOrigins { get; private set; } = [];

    public static void BindAppSettings(this IHostApplicationBuilder builder)
    {
        // Set default timeout for regular expressions.
        // https://learn.microsoft.com/en-us/dotnet/standard/base-types/best-practices#use-time-out-values
        AppDomain.CurrentDomain.SetData("REGEX_DEFAULT_MATCH_TIMEOUT", TimeSpan.FromMilliseconds(100));

        CorsOrigins = builder.Configuration.GetSection(nameof(CorsOrigins)).Get<string[]>() ?? [];
        builder.Configuration.GetSection(nameof(DevOptions)).Bind(DevOptions);
    }

    private static string GetVersion()
    {
        var entryAssembly = Assembly.GetEntryAssembly();
        var segments = (entryAssembly?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion ?? entryAssembly?.GetName().Version?.ToString() ?? "").Split('+');
        return segments[0] + (segments.Length > 0 ? $"+{segments[1][..Math.Min(7, segments[1].Length)]}" : "");
    }
}
