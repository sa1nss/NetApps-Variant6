using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Monitoring.Subscribers;
public class CriticalCounterSubscriber
{
    public int CriticalCount { get; private set; }
    public void OnStatusEvaluated(TelemetryReading r, SafetyStatus status)
    {
        if (status == SafetyStatus.Critical) CriticalCount++;
    }
}
