using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Processing;
public static class StatusEvaluator
{
    public static SafetyStatus Evaluate(SensorType type, double value) =>
        type switch
        {
            SensorType.Temperature => value switch
            {
                < 0 or > 80 => SafetyStatus.Critical,
                >= 60 => SafetyStatus.Warning,
                _ => SafetyStatus.Normal
            },
            SensorType.Vibration => value switch
            {
                > 5 => SafetyStatus.Critical,
                > 2.5 => SafetyStatus.Warning,
                _ => SafetyStatus.Normal
            },
            SensorType.Voltage => value switch
            {
                < 200 or > 240 => SafetyStatus.Critical,
                < 210 or > 230 => SafetyStatus.Warning,
                _ => SafetyStatus.Normal
            },
            SensorType.WaterFlow => value switch
            {
                < 2 or > 50 => SafetyStatus.Critical,
                < 5 or > 40 => SafetyStatus.Warning,
                _ => SafetyStatus.Normal
            },
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
}
