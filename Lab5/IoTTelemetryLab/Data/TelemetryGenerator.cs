using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Data;
public static class TelemetryGenerator
{
    public static List<TelemetryReading> GenerateRawBatch(
        string deviceId, int count, double minValue, double maxValue,
        bool demo = false)
    {
        if (count < 0 || minValue > maxValue)
            throw new ArgumentException("Invalid generation parameters");
        var readings = new List<TelemetryReading>();
        double[] sample = [1, 2, 4, 5, 20, 40, 45, 50, 55, -999];
        var start = demo ? new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc)
                         : DateTime.UtcNow;
        for (int i = 0; i < count; i++)
        {
            double value = demo
                ? (i % 20 == 19 ? double.NaN : sample[i % 10])
                : Random.Shared.NextDouble() < 0.1
                    ? (Random.Shared.Next(2) == 0 ? -999 : double.NaN)
                    : Math.Round(minValue + Random.Shared.NextDouble()
                        * (maxValue - minValue), 2);
            readings.Add(new(deviceId, value, start.AddSeconds(i * 5)));
        }
        return readings;
    }
}
