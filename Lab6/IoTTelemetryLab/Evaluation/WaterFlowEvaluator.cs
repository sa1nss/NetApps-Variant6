using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Evaluation;
public sealed class WaterFlowEvaluator : ISensorEvaluator
{
    public SafetyStatus Evaluate(double value) => value switch
    {
        < 2 or > 50 => SafetyStatus.Critical,
        < 5 or > 40 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}
