using System.Globalization;
using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
bool demo = args.Contains("--demo");
using var db = new AppDbContext();
db.Database.Migrate();
Console.WriteLine("=== Lab 3 / EF Core CRUD ===");
Console.WriteLine("Migrations: " + string.Join(", ", db.Database.GetAppliedMigrations()));
if (demo)
{
    foreach (var name in new[] { "water-06", "water-12", "water-19" })
        if (!db.Devices.Any(d => d.Name == name))
            Console.WriteLine($"Created {name}: {DeviceSeeder.SeedDevice(db, name, 50, 0, 60, true)} records");
}
else
{
    Console.WriteLine("Enter device name (empty to continue):");
    while (true)
    {
        var name = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(name)) break;
        if (db.Devices.Any(d => d.Name == name)) { Console.WriteLine("Already exists"); continue; }
        Console.WriteLine($"Created {name}: {DeviceSeeder.SeedDevice(db, name, 50, 0, 60)} records");
    }
}
foreach (var d in db.Devices.AsNoTracking().OrderBy(d => d.Id).ToList())
    Console.WriteLine($"Read: {d.Id} {d.Name}, records={db.Records.Count(r => r.DeviceId == d.Id)}");
// CRUD on a temporary device: demonstrate cascade without losing real data.
var temp = new Device { Name = "temp", Records = [new() { Value = 3, Pipe = 15, Timestamp = DateTime.UtcNow }] };
db.Devices.Add(temp); db.SaveChanges();
int tempId = temp.Id;
db.ChangeTracker.Clear();
var found = db.Devices.Single(d => d.Id == tempId);
found.Name = "temp-renamed"; db.SaveChanges();
Console.WriteLine($"Update: {found.Name}");
db.Devices.Remove(found); db.SaveChanges();
Console.WriteLine($"Delete: remaining records={db.Records.Count(r => r.DeviceId == tempId)}");
Console.WriteLine("Low readings (<5 l/min):");
var query = db.Records.GroupBy(r => r.Pipe)
    .OrderBy(g => g.Key)
    .Select(g => new PipeLowCount(g.Key, g.Count(r => r.Value < 5)));
foreach (var row in query.ToList())
    Console.WriteLine($"Pipe {row.Pipe} mm: {row.Count}");
if (!demo) Console.WriteLine(query.ToQueryString());
