using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using FluentValidation;
using IoTTelemetryLab.Validation;
using IoTTelemetryLab.Security;
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;
namespace IoTTelemetryLab.Controllers;
[ApiController]
[Authorize]
[Route("api/devices/{deviceId:int}/readings")]
public class TelemetryController(ITelemetryRepository repo, IValidator<CreateReadingRequest> validator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ReadingResponse>>> GetAll(int deviceId, [Range(1, 500)] int take = 50, CancellationToken ct = default)
    {
        if (!await repo.DeviceExistsAsync(deviceId, ct)) return NotFound();
        return (await repo.GetReadingsAsync(deviceId, take, ct)).Select(ToResponse).ToList();
    }

    [HttpGet("{readingId:int}")]
    public async Task<ActionResult<ReadingResponse>> GetById(int deviceId, int readingId, CancellationToken ct)
    {
        var r = await repo.GetReadingAsync(deviceId, readingId, ct);
        if (r is null) return NotFound();
        return ToResponse(r);
    }

    [HttpPost]
    [Authorize(Policy = "CanWriteReadings")]
    public async Task<ActionResult<ReadingResponse>> Create(int deviceId, CreateReadingRequest request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid) { validation.AddTo(ModelState); return ValidationProblem(ModelState); }
        if (!User.IsInRole(Roles.Admin) && !User.HasClaim("pipe", request.Pipe.ToString()))
            return Forbid();
        if (!await repo.DeviceExistsAsync(deviceId, ct)) return NotFound();
        var r = await repo.AddReadingAsync(deviceId, request.Value!.Value,
            request.Timestamp?.ToUniversalTime() ?? DateTime.UtcNow, request.Pipe, ct);
        return CreatedAtAction(nameof(GetById), new { deviceId, readingId = r.Id }, ToResponse(r));
    }

    private static ReadingResponse ToResponse(TelemetryRecord r) =>
        new(r.Id, r.DeviceId, r.Value, r.Timestamp, r.Pipe);
}
