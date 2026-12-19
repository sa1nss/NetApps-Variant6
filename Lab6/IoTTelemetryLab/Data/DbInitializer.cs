using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Identity;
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
        var users = sp.GetRequiredService<IUserRepository>();
        var hasher = sp.GetRequiredService<IPasswordHasher<AppUser>>();
        foreach (var (name, password, role, pipeScope) in new[]
        {
            ("admin", "Admin#12345", "Admin", ""),
            ("user", "User#12345", "User", ""),
            ("operator", "Operator#12345", "User", "15,25")
        })
        {
            if (await users.FindAsync(name, ct) is not null) continue;
            var user = new AppUser { UserName = name, Role = role, Scope = pipeScope };
            user.PasswordHash = hasher.HashPassword(user, password);
            await users.AddAsync(user, ct);
            sp.GetRequiredService<ILoggerFactory>().CreateLogger("Seed").LogWarning("Created demo account {UserName}; local use only", name);
        }
    }
}
