using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Processing;
public static class TelemetryCleaner
{
    public static IEnumerable<TelemetryReading> RemoveInvalid(
        IEnumerable<TelemetryReading> raw) =>
        raw.Where(r => !double.IsNaN(r.Value) && r.Value != -999);
}
