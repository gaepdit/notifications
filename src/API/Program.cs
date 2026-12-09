using API;
using API.Platform;
using ZLogger;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders().AddZLoggerConsole(options => options.UseJsonFormatter());
builder.ConfigureDatabase();

var app = builder.Build();

app.MapEndpoints();
await app.BuildDatabaseAsync();
await app.RunAsync();
