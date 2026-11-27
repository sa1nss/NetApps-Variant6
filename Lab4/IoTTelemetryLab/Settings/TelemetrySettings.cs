namespace IoTTelemetryLab.Settings;
public class TelemetrySettings
{
    public int ReadingCount { get; set; } = 50;
    public double MinValue { get; set; } = 0;
    public double MaxValue { get; set; } = 60;
}
