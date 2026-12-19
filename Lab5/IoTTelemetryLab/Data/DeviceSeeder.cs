using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;
namespace IoTTelemetryLab.Data;
public static class DeviceSeeder
{
    private static readonly int[] Pipes = [15, 25, 40];
    public static async Task<int> SeedAsync(ITelemetryRepository repo, string name,
        int count, double min, double max, bool demo, CancellationToken ct = default)
    {
        var device = await repo.AddDeviceAsync(name, ct);
        var raw = TelemetryGenerator.GenerateRawBatch(name, count, min, max, demo);
        var records = TelemetryCleaner.RemoveInvalid(raw)
            .Select((r, i) => new TelemetryRecord
            {
                Value = r.Value, Timestamp = r.Timestamp,
                Pipe = Pipes[demo ? i % Pipes.Length : Random.Shared.Next(Pipes.Length)]
            }).ToList();
        await repo.AddReadingsAsync(device.Id, records, ct);
        return records.Count;
    }
}
