using System.Globalization;
using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;
using IoTTelemetryLab.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
bool demo = args.Contains("--demo");
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
var ct = cts.Token;
var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args.Where(a => a != "--demo").ToArray(),
    ContentRootPath = AppContext.BaseDirectory
});
var csb = new SqliteConnectionStringBuilder(builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Missing connection string"));
csb.DataSource = Path.Combine(AppContext.BaseDirectory, csb.DataSource);
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(csb.ConnectionString)
    .LogTo(SqlCommandCounter.OnLog, new[] { DbLoggerCategory.Database.Command.Name }, LogLevel.Information));
builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();
builder.Services.Configure<TelemetrySettings>(builder.Configuration.GetSection("Telemetry"));
using var host = builder.Build();
using var scope = host.Services.CreateScope();
var services = scope.ServiceProvider;
try
{
    await services.GetRequiredService<AppDbContext>().Database.MigrateAsync(ct);
    var repo = services.GetRequiredService<ITelemetryRepository>();
    var settings = services.GetRequiredService<IOptions<TelemetrySettings>>().Value;
    Console.WriteLine("=== Lab 4 / async repository ===");
    if ((await repo.GetAllDevicesAsync(ct)).Count == 0)
        foreach (var name in new[] { "water-06", "water-12", "water-19" })
            Console.WriteLine($"Created {name}: {await DeviceSeeder.SeedAsync(repo, name,
                settings.ReadingCount, settings.MinValue, settings.MaxValue, demo, ct)} records");
    SqlCommandCounter.Reset();
    var devices = await repo.GetAllDevicesAsync(ct);
    foreach (var d in devices) Console.WriteLine($"N+1 {d.Name}: {await repo.CountRecordsAsync(d.Id, ct)}");
    Console.WriteLine($"N+1 SQL: {SqlCommandCounter.Count}");
    SqlCommandCounter.Reset();
    var summaries = await repo.GetSummariesAsync(ct);
    foreach (var s in summaries) Console.WriteLine($"Projection {s.Name}: {s.RecordsCount}");
    Console.WriteLine($"Projection SQL: {SqlCommandCounter.Count}");
    if (summaries.Count > 0)
    {
        SqlCommandCounter.Reset();
        var d = await repo.GetDeviceWithRecordsAsync(summaries[0].Id, ct);
        Console.WriteLine($"Include {d?.Name}: {d?.Records.Count}; SQL: {SqlCommandCounter.Count}");
    }
    var temp = await repo.AddDeviceAsync("temp-sensor", ct);
    Console.WriteLine($"Rename: {await repo.RenameDeviceAsync(temp.Id, "temp-renamed", ct)}");
    Console.WriteLine("A: Low readings by pipe (<5 l/min)");
    SqlCommandCounter.Reset();
    foreach (var row in await repo.GetLowCountsByPipeAsync(ct))
        Console.WriteLine($"Pipe {row.Pipe} mm: {row.Count}");
    Console.WriteLine($"A SQL: {SqlCommandCounter.Count}");
    int pipe = 25;
    if (!demo)
    {
        Console.Write("Pipe (15/25/40, default 25): ");
        if (int.TryParse(Console.ReadLine(), out int entered) && entered is 15 or 25 or 40)
            pipe = entered;
    }
    Console.WriteLine($"B: Minimum by device, pipe {pipe} mm");
    SqlCommandCounter.Reset();
    foreach (var row in await repo.GetMinimumByPipeAsync(pipe, ct))
        Console.WriteLine($"{row.Name}: {row.Minimum?.ToString("F2") ?? "null"}");
    Console.WriteLine($"B SQL: {SqlCommandCounter.Count}");
    Console.WriteLine($"Delete temp: {await repo.DeleteDeviceAsync(temp.Id, ct)}");
}
catch (OperationCanceledException) { Console.WriteLine("Cancelled"); }
