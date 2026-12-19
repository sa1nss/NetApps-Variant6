using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;
namespace IoTTelemetryLab.Controllers;
[ApiController]
[Route("api/devices/{deviceId:int}/readings")]
public class TelemetryController(ITelemetryRepository repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ReadingResponse>>> GetAll(int deviceId, int take = 50, CancellationToken ct = default)
    {
        if (!await repo.DeviceExistsAsync(deviceId, ct)) return NotFound();
        return (await repo.GetReadingsAsync(deviceId, Math.Clamp(take, 1, 500), ct)).Select(ToResponse).ToList();
    }

    [HttpGet("{readingId:int}")]
    public async Task<ActionResult<ReadingResponse>> GetById(int deviceId, int readingId, CancellationToken ct)
    {
        var r = await repo.GetReadingAsync(deviceId, readingId, ct);
        if (r is null) return NotFound();
        return ToResponse(r);
    }

    [HttpPost]
    public async Task<ActionResult<ReadingResponse>> Create(int deviceId, CreateReadingRequest request, CancellationToken ct)
    {
        if (!await repo.DeviceExistsAsync(deviceId, ct)) return NotFound();
        var r = await repo.AddReadingAsync(deviceId, request.Value, request.Timestamp ?? DateTime.UtcNow, ct);
        return CreatedAtAction(nameof(GetById), new { deviceId, readingId = r.Id }, ToResponse(r));
    }

    private static ReadingResponse ToResponse(TelemetryRecord r) =>
        new(r.Id, r.DeviceId, r.Value, r.Timestamp);
}
