using System.Globalization;
using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
bool demo = args.Contains("--demo");
var raw = TelemetryGenerator.GenerateRawBatch("water-06", 50, 0, 60, demo);
var cleaned = TelemetryCleaner.RemoveInvalid(raw).ToList();
Console.WriteLine("=== Lab 1 / WaterFlow (l/min) ===");
Console.WriteLine($"Raw: {raw.Count}; Cleaned: {cleaned.Count}");
foreach (var status in Enum.GetValues<SafetyStatus>())
    Console.WriteLine($"{status}: {TelemetryAnalytics.CountByStatus(
        cleaned, SensorType.WaterFlow, status)}");
var result = TelemetryAnalytics.AboveAverage(cleaned);
Console.WriteLine($"Mean: {result.Mean:F2}; Above mean: {result.Count}");
Console.WriteLine("Boundary checks:");
foreach (double value in new double[] { 1, 2, 5, 40, 50, 51 })
    Console.WriteLine($"{value}: {StatusEvaluator.Evaluate(SensorType.WaterFlow, value)}");
