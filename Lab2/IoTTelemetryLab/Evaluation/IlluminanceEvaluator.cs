using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Evaluation;
public sealed class IlluminanceEvaluator : ISensorEvaluator
{
    public SafetyStatus Evaluate(double value) => value switch
    {
        < 50 or > 10000 => SafetyStatus.Critical,
        < 100 or > 5000 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}
