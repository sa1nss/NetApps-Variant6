using IoTTelemetryLab.Models;
using IoTTelemetryLab.Evaluation;
namespace IoTTelemetryLab.Monitoring;
public class TelemetryMonitor(SensorEvaluatorRegistry registry, SensorType type)
{
    public event Action<TelemetryReading, SafetyStatus>? OnStatusEvaluated;
    public void Process(TelemetryReading reading)
    {
        var status = registry.Evaluate(type, reading.Value);
        OnStatusEvaluated?.Invoke(reading, status);
    }
}
