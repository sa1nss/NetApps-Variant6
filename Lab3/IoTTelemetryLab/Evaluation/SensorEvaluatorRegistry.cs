using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Evaluation;
public class SensorEvaluatorRegistry
{
    private readonly Dictionary<SensorType, ISensorEvaluator> evaluators = new();
    public void Register(SensorType type, ISensorEvaluator evaluator) =>
        evaluators[type] = evaluator;
    public void Register(SensorType type, Func<double, SafetyStatus> func) =>
        Register(type, new FuncEvaluator(func));
    public SafetyStatus Evaluate(SensorType type, double value) =>
        evaluators.TryGetValue(type, out var evaluator)
            ? evaluator.Evaluate(value)
            : throw new InvalidOperationException($"No evaluator for {type}");

    private sealed class FuncEvaluator(Func<double, SafetyStatus> func)
        : ISensorEvaluator
    {
        public SafetyStatus Evaluate(double value) => func(value);
    }
}
