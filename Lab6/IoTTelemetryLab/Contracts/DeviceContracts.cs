using System.ComponentModel.DataAnnotations;
namespace IoTTelemetryLab.Contracts;
public record DeviceNameRequest([Required, StringLength(100)] string Name);
