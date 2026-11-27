using Microsoft.EntityFrameworkCore;
using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Data;
public class TelemetryRepository(AppDbContext db) : ITelemetryRepository
{
    public async Task<Device> AddDeviceAsync(string name, CancellationToken ct = default)
    {
        var device = new Device { Name = name };
        db.Devices.Add(device);
        await db.SaveChangesAsync(ct);
        return device;
    }

    public async Task AddReadingsAsync(int deviceId, IEnumerable<TelemetryRecord> readings, CancellationToken ct = default)
    {
        var list = readings.ToList();
        foreach (var r in list) r.DeviceId = deviceId;
        db.Records.AddRange(list);
        await db.SaveChangesAsync(ct);
    }

    public Task<List<Device>> GetAllDevicesAsync(CancellationToken ct = default) =>
        db.Devices.AsNoTracking().OrderBy(d => d.Id).ToListAsync(ct);

    public Task<Device?> GetDeviceWithRecordsAsync(int id, CancellationToken ct = default) =>
        db.Devices.AsNoTracking().Include(d => d.Records)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public Task<int> CountRecordsAsync(int deviceId, CancellationToken ct = default) =>
        db.Records.CountAsync(r => r.DeviceId == deviceId, ct);

    public Task<List<DeviceSummary>> GetSummariesAsync(CancellationToken ct = default) =>
        db.Devices.OrderBy(d => d.Id)
            .Select(d => new DeviceSummary(d.Id, d.Name, d.Records.Count))
            .ToListAsync(ct);

    public async Task<bool> RenameDeviceAsync(int id, string name, CancellationToken ct = default)
    {
        var device = await db.Devices.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (device is null) return false;
        device.Name = name;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteDeviceAsync(int id, CancellationToken ct = default)
    {
        var device = await db.Devices.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (device is null) return false;
        db.Devices.Remove(device);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public Task<List<PipeLowCount>> GetLowCountsByPipeAsync(CancellationToken ct = default) =>
        db.Records.GroupBy(r => r.Pipe)
            .OrderBy(g => g.Key)
            .Select(g => new PipeLowCount(g.Key, g.Count(r => r.Value < 5))).ToListAsync(ct);

    public Task<List<DevicePipeMinimum>> GetMinimumByPipeAsync(int pipe, CancellationToken ct = default) =>
        db.Devices.OrderBy(d => d.Id)
            .Select(d => new DevicePipeMinimum(d.Id, d.Name,
                d.Records.Where(r => r.Pipe == pipe)
                    .Min(r => (double?)r.Value)))
            .ToListAsync(ct);

}
