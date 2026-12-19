using IoTTelemetryLab.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
namespace IoTTelemetryLab.Data;
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        await sp.GetRequiredService<AppDbContext>().Database.MigrateAsync(ct);
        var repo = sp.GetRequiredService<ITelemetryRepository>();
        var settings = sp.GetRequiredService<IOptions<TelemetrySettings>>().Value;
        if ((await repo.GetAllDevicesAsync(ct)).Count == 0)
            foreach (var name in new[] { "water-06", "water-12", "water-19" })
                await DeviceSeeder.SeedAsync(repo, name, settings.ReadingCount,
                    settings.MinValue, settings.MaxValue,
                    sp.GetRequiredService<IConfiguration>().GetValue<bool>("DemoSeed"), ct);
    }
}
