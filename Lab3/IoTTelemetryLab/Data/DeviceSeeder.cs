using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;
namespace IoTTelemetryLab.Data;
public static class DeviceSeeder
{
    private static readonly int[] Pipes = [15, 25, 40];
    public static int SeedDevice(AppDbContext context, string name,
        int count, double min, double max, bool demo = false)
    {
        var device = new Device { Name = name };
        var raw = TelemetryGenerator.GenerateRawBatch(name, count, min, max, demo);
        device.Records = TelemetryCleaner.RemoveInvalid(raw)
            .Select((r, i) => new TelemetryRecord
            {
                Value = r.Value, Timestamp = r.Timestamp,
                Pipe = Pipes[demo ? i % Pipes.Length : Random.Shared.Next(Pipes.Length)]
            }).ToList();
        context.Devices.Add(device);
        context.SaveChanges();
        return device.Records.Count;
    }
}
