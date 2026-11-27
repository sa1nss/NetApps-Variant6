using System.Globalization;
using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;
using IoTTelemetryLab.Evaluation;
using IoTTelemetryLab.Monitoring;
using IoTTelemetryLab.Monitoring.Subscribers;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const SensorType type = SensorType.Illuminance;
var registry = EvaluatorSetup.CreateDefaultRegistry();
registry.Register(type, new IlluminanceEvaluator());
double[] tests = [25, 50, 99, 100, 5000, 5001, 10000, 10001];
var data = tests.Select((v, i) => new TelemetryReading("light-06", v,
    new DateTime(2026, 1, 1, 12, 0, 0).AddSeconds(i * 5))).ToList();
var classResults = data.Select(r => registry.Evaluate(type, r.Value)).ToArray();
Console.WriteLine("=== Lab 2 / Illuminance (lx) ===");
foreach (var r in data)
    Console.WriteLine($"Class: {r.Value} => {registry.Evaluate(type, r.Value)}");
registry.Register(type, value => value switch
{
    < 50 or > 10000 => SafetyStatus.Critical,
    < 100 or > 5000 => SafetyStatus.Warning,
    _ => SafetyStatus.Normal
});
var funcResults = data.Select(r => registry.Evaluate(type, r.Value)).ToArray();
Console.WriteLine($"Class == Func: {classResults.SequenceEqual(funcResults)}");
var monitor = new TelemetryMonitor(registry, type);
var counter = new CriticalCounterSubscriber();
monitor.OnStatusEvaluated += ConsoleAlertSubscriber.OnStatusEvaluated;
monitor.OnStatusEvaluated += counter.OnStatusEvaluated;
monitor.OnStatusEvaluated += ColorConsoleSubscriber.OnStatusEvaluated;
var cleaned = TelemetryCleaner.RemoveInvalid(data).ToList();
foreach (var r in cleaned) monitor.Process(r);
Console.WriteLine($"Critical (event): {counter.CriticalCount}");
Console.WriteLine($"Critical (LINQ): {TelemetryAnalytics.CountByStatus(
    cleaned, type, SafetyStatus.Critical, registry)}");
monitor.OnStatusEvaluated -= ColorConsoleSubscriber.OnStatusEvaluated;
