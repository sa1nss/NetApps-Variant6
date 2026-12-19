namespace IoTTelemetryLab.Contracts;
public record CreateReadingRequest(double? Value, DateTime? Timestamp, int Pipe);
public record ReadingResponse(int Id, int DeviceId, double Value, DateTime Timestamp, int Pipe);
