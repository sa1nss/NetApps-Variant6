using IoTTelemetryLab.Evaluation;
using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Processing;
public static class TelemetryAnalytics
{
    public static int CountByStatus(IEnumerable<TelemetryReading> readings,
        SensorType type, SafetyStatus target, SensorEvaluatorRegistry registry) =>
        readings.Count(r => registry.Evaluate(type, r.Value) == target);

    public static (double? Mean, int Count) AboveAverage(
        IEnumerable<TelemetryReading> readings)
    {
        var values = readings.Select(r => r.Value).ToList();
        if (values.Count == 0) return (null, 0);
        double mean = values.Average();
        return (mean, values.Count(v => v > mean));
    }
}
