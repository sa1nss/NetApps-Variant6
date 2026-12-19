namespace IoTTelemetryLab.Data;
public static class SqlCommandCounter
{
    private static readonly AsyncLocal<Counter?> Current = new();
    private sealed class Counter { public int Value; }
    public static int Count => Current.Value?.Value ?? 0;
    public static void Reset() => Current.Value = new Counter();
    public static void OnLog(string message)
    {
        if (message.Contains("Executed DbCommand") && Current.Value is { } c)
            Interlocked.Increment(ref c.Value);
    }
}
