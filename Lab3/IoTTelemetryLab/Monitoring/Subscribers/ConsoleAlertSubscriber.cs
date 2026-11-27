using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Monitoring.Subscribers;
public static class ConsoleAlertSubscriber
{
    public static void OnStatusEvaluated(TelemetryReading r, SafetyStatus status)
    {
        if (status == SafetyStatus.Critical)
            Console.WriteLine($"[ALERT] {r.DeviceId}: {r.Value:F2}");
    }
}
