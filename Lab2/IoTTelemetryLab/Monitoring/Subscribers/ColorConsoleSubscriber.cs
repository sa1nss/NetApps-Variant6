using IoTTelemetryLab.Models;
namespace IoTTelemetryLab.Monitoring.Subscribers;
public static class ColorConsoleSubscriber
{
    public static void OnStatusEvaluated(TelemetryReading r, SafetyStatus status)
    {
        var previous = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = status switch
            {
                SafetyStatus.Critical => ConsoleColor.Red,
                SafetyStatus.Warning => ConsoleColor.Yellow,
                _ => ConsoleColor.Green
            };
            Console.WriteLine($"[{status,-8}] {r.Timestamp:HH:mm:ss} " +
                              $"{r.Value,8:F2} lx");
        }
        finally { Console.ForegroundColor = previous; }
    }
}
